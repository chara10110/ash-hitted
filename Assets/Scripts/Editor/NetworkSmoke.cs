using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using UnityEngine;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine.UI;

// Edit-mode loopback test. No production accounts, public network or scene needed.
// Unity -batchmode -nographics -projectPath ... -executeMethod NetworkSmoke.Run -quit
public static class NetworkSmoke
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static FieldInfo Field(object o, string n) => o.GetType().GetField(n, Private);
    private static void Tick(object o) => o.GetType().GetMethod("Update", Private).Invoke(o, null);
    private static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception("NetworkSmoke failed " + label);
        Debug.Log("NetworkSmoke PASS " + label);
    }

    private sealed class ByteStream : System.IO.MemoryStream
    {
        public ByteStream(byte[] bytes) : base(bytes) { }
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));
    }

    private static void CheckScene()
    {
        const string path = "Assets/Scenes/SampleScene.unity";
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            T Get<T>() where T : Component => scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true)).First();
            UnityEngine.Object Ref(Component owner, string field) =>
                new SerializedObject(owner).FindProperty(field).objectReferenceValue;
            string Label(Component owner, string field) =>
                ((Button)Ref(owner, field)).GetComponentInChildren<TMP_Text>(true).text;
            var lobby = Get<LobbyController>();
            Check(Label(lobby, "_readyButton") == "准备" &&
                Ref(lobby, "_readyButtonText") == ((Button)Ref(lobby, "_readyButton")).GetComponentInChildren<TMP_Text>(true),
                "ready text binding");
            var start = Get<StartPageController>();
            Check(Label(start, "_registerSaveButton") == "注册并登录" && Label(start, "_loginSaveButton") == "登录" &&
                Label(start, "_loginToRegisterButton").Contains("去注册"), "login labels");
            var iron = Get<IronPageController>();
            Check(Label(iron, "_cardToPassButton") == "选择被动" && Label(iron, "_passToCardButton") == "返回选牌", "configuration navigation");
            var game = Get<GameController>();
            var menu = Get<MainPageController>();
            var tutorial = Get<TutorialController>();
            Check(Ref(menu, "_tutorialController") == tutorial && Ref(tutorial, "_gameController") == game &&
                Ref(tutorial, "_mainPage") == menu.gameObject, "tutorial navigation");
            foreach (string key in new[] { "_step1PlayPanel", "_step1DonePanel", "_step2ResponsePanel", "_step2DonePanel" })
                Check(((GameObject)Ref(tutorial, key)).GetComponentInChildren<Button>(true) != null, key);
            Check(Ref(game, "_exitConfirmPrefab") && Ref(game, "_opConnectionText") && Ref(game, "_myConnectionText"),
                "exit and reconnect controls");
        }
        finally { if (opened) EditorSceneManager.CloseScene(scene, true); }
    }

    private static void CheckPassives()
    {
        const string guard = CharacterLibrary.CHARACTER_WIND_ALLEY_GUARD;
        const string su = CharacterLibrary.CHARACTER_SU;
        const string kz = CharacterLibrary.CHARACTER_KEZHI;
        GameState Match(string id, int first, int second, int third)
        {
            var state = new GameState();
            GameLogic.InitializeGame(state, 1, "A", 2, "B", new IronConfig
            {
                characterId = id,
                selectedCardIds = CharacterLibrary.GetCharacter(id).cardPoolCardIds.Take(3).ToList(),
                selectedPassiveIndices = new List<int> { first, second, third }
            });
            state.currentTurnPlayerId = 1;
            state.phase = GamePhase.Playing;
            return state;
        }

        int Shield(GamePlayerState p) => p.buffs.Sum(b => b.shieldStacks);
        void Start(GameState state, int id) => GameLogic.ExecuteTurnStartSequence(state, id).ToList();

        var g = Match(guard, 0, 0, 0);
        Check(g.sharedDrawPileCardIds.Count(id => id == 1) == CardLibrary.GetCardById(1).deckCount + 5, "guard extra strikes");
        g.sharedDrawPileCardIds = new List<int> { 1, 1, 1 };
        GameLogic.StartTurn(g, 1);
        g.sharedDrawPileCardIds.Add(130);
        Start(g, 1);
        Check(!g.playerA.handCardIds.Contains(130), "guard first search cannot retry");
        g.currentSituation = 1;
        Start(g, 1);
        Check(g.playerA.playCount == 2, "guard mid action");

        g = Match(guard, 1, 1, 0);
        g.sharedDrawPileCardIds = new List<int> { 2, 2, 2, 130 };
        GameLogic.StartTurn(g, 1);
        Start(g, 1);
        Check(g.playerA.handCardIds.Count(id => id == 1) == 1 && g.playerA.handCardIds.Contains(130), "guard first hand");
        g.firstPlayerId = 1;
        g.firstPlayerTurnsCompleted = 3;
        GameLogic.CheckAndAdvanceSituation(g, 1);
        Start(g, 1);
        Check(g.playerA.handCardIds.Count(id => id == 1) == 2, "guard phase reset");
        g.currentSituation = 2;
        Start(g, 1);
        Start(g, 1);
        Check(Shield(g.playerA) == 5, "guard late shield once");

        g = Match(guard, 2, 2, 1);
        g.sharedDrawPileCardIds = new List<int> { 131, 2 };
        GameLogic.StartTurn(g, 1);
        Check(g.playerA.hp == 41 && GameLogic.RequestPlayCard(g, 1, 0, out _) != null &&
            g.playerA.handCardIds.SequenceEqual(new[] { 2 }), "guard heal and own card draw");
        g = Match(guard, 2, 2, 1);
        g.sharedDrawPileCardIds = new List<int> { 147, 2 };
        GameLogic.StartTurn(g, 1);
        Check(GameLogic.RequestPlayCard(g, 1, 0, out _) != null && g.playerA.handCardIds.Count == 0, "guard foreign card");

        int Damage(GameState state, int phase, bool attack)
        {
            state.currentSituation = phase;
            var stats = new GameStats();
            stats.SetPhysicalDamage(2);
            typeof(GameLogic).GetMethod("ApplyPassiveDamageModifiers", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { state, attack ? state.playerA : state.playerB,
                    attack ? state.playerB : state.playerA, stats });
            return stats.physicalDamage;
        }
        g = Match(guard, 2, 0, 2);
        Check(Damage(g, 0, false) == 1 && Damage(g, 1, false) == 2 && Damage(g, 2, true) == 3, "guard phase damage");

        g = Match(su, 0, 0, 0);
        Check(GameLogic.DrawInitialCards(g, 1).Count == 8 &&
            GameLogic.SelectInitialHand(g, 1, new List<int> { 0, 1, 2, 3, 4 }) &&
            g.playerA.handCardIds.Count == 6 && g.playerA.handCardIds.Contains(143), "su guaranteed opening gift");
        g.sharedDrawPileCardIds = new List<int> { 2, 2 };
        int before = g.playerA.handCardIds.Count(id => id == 71);
        GameLogic.StartTurn(g, 1);
        Start(g, 1);
        Check(g.playerA.handCardIds.Count(id => id == 71) == before + 1 &&
            GameLogic.GetEffectiveKeywords(CardLibrary.GetCardById(71), g.playerA).HasFlag(CardKeyword.Instant), "su instant rewind once");

        g = Match(su, 1, 1, 1);
        g.sharedDrawPileCardIds.Clear();
        g.playerA.discardPileCardIds.AddRange(new[] { 1, 2, 3 });
        GameLogic.ApplyEndTurnCleanup(g, 1);
        Check(g.playerA.discardPileCardIds.Count == 3 && CardLibrary.GetCardById(g.playerA.handCardIds.Single())
            .keyword.HasFlag(CardKeyword.Response), "su response without deck and no early recovery");
        g.currentSituation = 1;
        foreach (var step in GameLogic.ExecuteEndTurnSequence(g, 1))
            if (step.effectType == "passive_su_2b_choose") g.recoveryIndex = 1;
        Check(g.playerA.handCardIds.Last() == 2 && g.playerA.discardPileCardIds.SequenceEqual(new[] { 1, 3 }), "su chosen mid recovery");
        g.playerA.handCardIds.Add(3);
        g.pendingCardId = 1;
        g.pendingPlayedByPlayerId = 2;
        GameLogic.ResolveRespondCard(g, 1, g.playerA.handCardIds.Count - 1);
        Check(Shield(g.playerA) == 1, "su successful response shield");

        Check(CardLibrary.GetDefaultCards().Where(c => c.HasTag("mentions_reveal")).Select(c => c.cardId)
            .OrderBy(id => id).SequenceEqual(new[] { 144, 145 }), "su printed reveal wording");
        g = Match(su, 2, 2, 2);
        g.sharedDrawPileCardIds = new List<int> { 1, 1, 1, 1 };
        g.playerB.handCardIds.AddRange(new[] { 1, 2 });
        g.playerB.revealedCardIds.Add(0);
        GameLogic.StartTurn(g, 1);
        Start(g, 2);
        Check(g.playerA.handCardIds.Count == 3 && g.playerA.handCardIds.Count(id => id == 144 || id == 145) == 2
            && g.playerB.revealedCardIds.SequenceEqual(new[] { 0, 1 }), "su either turn grant and hidden target");
        g.currentSituation = 1;
        g.firstPlayerId = 1;
        g.firstPlayerTurnsCompleted = 7;
        GameLogic.CheckAndAdvanceSituation(g, 1);
        GameLogic.DrawCardsToHand(g, g.playerB, 1);
        Check(g.playerB.revealedCardIds.SequenceEqual(Enumerable.Range(0, g.playerB.handCardIds.Count)), "su late reveal includes new draws");

        g = Match(kz, 0, 0, 0);
        Check(g.playerA.handCardIds.Count == 2 && g.playerA.selectedCardIds.Contains(g.playerA.handCardIds[0])
            && CardLibrary.GetCardById(g.playerA.handCardIds[1]).level == 3, "kezhi starting cards");
        g.sharedDrawPileCardIds = new List<int> { 1, 149, 2, 147, 3 };
        GameLogic.StartTurn(g, 1);
        Check(g.playerA.handCardIds.Last() == 149 && g.sharedDrawPileCardIds.SequenceEqual(new[] { 147, 1, 2, 3 }), "kezhi top chosen cards");
        g = Match(kz, 1, 1, 1);
        g.currentSituation = 2;
        g.sharedDrawPileCardIds = new List<int> { 1, 2, 3, 4 };
        Check(GameLogic.ExecuteTurnStartSequence(g, 1).First(step => step.isDivination) != null && g.pendingDivinationX == 3, "kezhi late divination");
        GameLogic.CompleteDivinationPassives(g, g.playerA);
        Check(g.playerB.hp == 37 && Shield(g.playerA) == 1, "kezhi spell and shield");
        g.playerB.hp = 1;
        g.pendingDivinationX = 1;
        GameLogic.CompleteDivinationPassives(g, g.playerA);
        Check(g.phase == GamePhase.Ended, "kezhi lethal divination");
        g = Match(kz, 2, 2, 2);
        Check(Damage(g, 0, false) == 0, "kezhi physical reduction");
        g.sharedDrawPileCardIds = new List<int> { 1, 2, 3 };
        GameLogic.ExecuteEndTurnSequence(g, 1).ToList();
        Check(g.pendingDivinationX == 2 && g.playerA.hp == 41, "kezhi end divination and heal");
        GameLogic.ApplyEndTurnCleanup(g, 2);
        Check(g.playerA.hp == 42, "kezhi opposing turn heal");
    }

    public static void Run()
    {
        CheckScene();
        CheckPassives();
        CardCatalogExport.Run();
        var data = System.Text.Encoding.UTF8.GetBytes("ok\n牌\r\n\n下一行\n");
        var reader = new NetworkStreamReader(new ByteStream(data));
        Check(reader.ReadNextLine() == "ok" && reader.ReadNextLine() == "牌" &&
            reader.ReadNextLine() == "下一行" && reader.ReadNextLine() == null, "split UTF-8 and CRLF");
        var win = new ReplayWindow("test");
        var receiver = new ReplayWindow("test");
        var first = win.Pack("牌");
        win.Pack("选择");
        Check(receiver.Accept(first, out var body) && body == "牌" &&
            receiver.Accept(first, out body) && body == null, "duplicate suppressed");
        string replay = null;
        Check(win.Replay(receiver.Received, f => replay = f) &&
            receiver.Accept(replay, out body) && body == "选择", "replay only missing frame");
        var root = new GameObject("NetworkSmoke");
        var server = root.AddComponent<Server>();
        var host = root.AddComponent<Client>();
        var guest = new GameObject("Guest").AddComponent<Client>();
        var viewer = new GameObject("Viewer").AddComponent<Client>();
        var path = System.IO.Path.Combine(Application.temporaryCachePath, Guid.NewGuid() + ".json");
        var listener = new TcpListener(IPAddress.Loopback, 0);
        try
        {
            var accounts = new AccountManager(path);
            accounts.Register("host123", "test123", "房主甲", out _);
            accounts.Register("guest123", "test123", "玩家乙", out _);
            accounts.Register("viewer123", "test123", "旁观者", out _);
            var manager = new GameManager(server);
            Field(server, "_accountManager").SetValue(server, accounts);
            Field(server, "_gameManager").SetValue(server, manager);
            void Listen()
            {
                listener.Start();
                Field(server, "_listener").SetValue(server, listener);
                Field(server, "<IsRunning>k__BackingField").SetValue(server, true);
                var thread = new Thread(() => typeof(Server).GetMethod("ListenLoop", Private).Invoke(server, null)) { IsBackground = true };
                Field(server, "_listenThread").SetValue(server, thread);
                thread.Start();
            }
            Listen();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            void Wait(Func<bool> done, string label)
            {
                var timer = System.Diagnostics.Stopwatch.StartNew();
                while (!done() && timer.ElapsedMilliseconds < 7000)
                {
                    Tick(server); Tick(host); Tick(guest); Tick(viewer);
                    Thread.Sleep(10);
                }
                Check(done(), label);
            }
            int hostEnds = 0, guestEnds = 0, chats = 0, starts = 0;
            GameEndInfo result = null;
            host.OnGameEnd += info => { hostEnds++; result = info; };
            guest.OnGameEnd += info => { guestEnds++; result = info; };
            host.OnGameStart += state => starts++;
            host.OnChatBroadcast += (id, name, text) => { if (text == "断线期间的牌") chats++; };
            host.Connect("127.0.0.1", port);
            guest.Connect("127.0.0.1", port);
            Wait(() => host.IsConnected && guest.IsConnected, "async connect");
            host.Login("host123", "test123");
            guest.Login("guest123", "test123");
            Wait(() => host.IsLoggedIn && guest.IsLoggedIn, "login");
            host.CreateRoom("中文测试房");
            Wait(() => server.GetRoom(1) != null, "create");
            guest.JoinRoom(1);
            Wait(() => server.GetRoom(1).GetPlayerCount() == 2, "join");
            host.SendReady();
            guest.SendReady();
            Wait(() => manager.HasGame(1), "initial draw");
            var game = manager.GetGameState(1);
            var seat = accounts.GetConnection("host123");
            seat.Disconnect();
            Wait(() => seat.ResumeUntil.HasValue && host.IsReconnecting, "host offline");
            guest.SendChat("断线期间的牌");
            host.SelectInitialHand(new List<int>{0,1,2,3,4});
            guest.SelectInitialHand(new List<int>{0,1,2,3,4});
            Wait(() => chats == 1 && starts == 1 && !host.IsReconnecting, "bidirectional replay");
            Check(server.GetRoom(1).hostName == "host123" && manager.GetGameState(1) == game, "same host and game");
            seat.Disconnect();
            Wait(() => seat.ResumeUntil.HasValue, "second loss");
            Wait(() => seat.ResumeUntil == null && !host.IsReconnecting, "second recovery");
            viewer.Connect("127.0.0.1", port);
            Wait(() => viewer.IsConnected, "viewer connected");
            viewer.Login("viewer123", "test123");
            Wait(() => viewer.IsLoggedIn, "viewer login");
            viewer.SpectateRoom(1);
            Wait(() => server.GetRoom(1).GetSpectatorCount() == 1, "spectate");
            viewer.LeaveRoom();
            Wait(() => server.GetRoom(1).GetSpectatorCount() == 0, "viewer left");
            Check(manager.GetGameState(1) == game && hostEnds == 0 && guestEnds == 0, "spectator cannot forfeit");
            var guestSeat = accounts.GetConnection("guest123");
            guestSeat.Disconnect();
            Wait(() => guestSeat.ResumeUntil.HasValue, "guest disconnected");
            Wait(() => guestSeat.ResumeUntil == null && !guest.IsReconnecting, "guest recovered");
            guest.LeaveRoom();
            Wait(() => hostEnds == 1, "guest leaves");
            Check(result.winnerPlayerId == host.PlayerId && !manager.HasGame(1) && guestEnds == 0, "host wins once");
            guest.JoinRoom(1);
            Wait(() => server.GetRoom(1).GetPlayerCount() == 2, "join again");
            host.SendReady();
            guest.SendReady();
            Wait(() => manager.HasGame(1), "new game");
            host.LeaveRoom();
            Wait(() => guestEnds == 1, "host quits during initial draw");
            Check(result.winnerPlayerId == guest.PlayerId && server.GetRoom(1).hostName == "guest123", "guest wins on host quit");
            host.JoinRoom(1);
            Wait(() => server.GetRoom(1).GetPlayerCount() == 2, "host rejoins as guest");
            host.SendReady();
            guest.SendReady();
            Wait(() => manager.HasGame(1), "third game");
            seat = guestSeat;
            seat.Disconnect();
            Wait(() => seat.ResumeUntil.HasValue, "host grace");
            seat.ResumeUntil = DateTime.UtcNow.AddSeconds(-1);
            Wait(() => hostEnds == 2, "expired host");
            Check(result.winnerPlayerId == host.PlayerId && result.reason == "重连超时" &&
                server.GetRoom(1).hostName == "host123" && guestEnds == 1, "guest wins and inherits room");
            Wait(() => !guest.IsLoggedIn, "expired session rejected");
            server.StopServer();
            Wait(() => host.IsReconnecting, "server stopped, client retrying");
            Check(server.GetRoom(1) == null, "shutdown clears rooms");
            listener = new TcpListener(IPAddress.Loopback, port);
            Listen();
            Wait(() => !host.IsLoggedIn, "restarted server rejects stale session");
            host.Connect("127.0.0.1", port);
            Wait(() => host.IsConnected, "connect to restarted server");
            host.Login("host123", "test123");
            Wait(() => host.IsLoggedIn, "login after server restart");
            TutorialReadyDTO ready = null;
            host.OnTutorialReady += dto => ready = dto;
            host.SendTutorialStart(1);
            Wait(() => ready?.step == 1, "tutorial start");
            var session = accounts.GetConnection("host123");
            var games = (GameManager)Field(server, "_gameManager").GetValue(server);
            int firstRoom = session.RoomId;
            var firstLesson = games.GetGameState(firstRoom);
            Check(ready.initialHp == firstLesson.GetPlayer(host.PlayerId).hp &&
                firstLesson.GetPlayer(host.PlayerId).handCardIds.SequenceEqual(new[] { 1 }) &&
                firstLesson.firstPlayerId == host.PlayerId, "tutorial opening hand");
            host.SendTutorialStart(2);
            Wait(() => ready?.step == 2, "tutorial response");
            var second = games.GetGameState(session.RoomId);
            Check(!games.HasGame(firstRoom) && second.GetPlayer(host.PlayerId).handCardIds.SequenceEqual(new[] { 79 }) &&
                second.GetOpponent(host.PlayerId).handCardIds.SequenceEqual(new[] { 31 }) &&
                second.firstPlayerId != host.PlayerId, "tutorial replacement and response hand");
            host.LeaveRoom();
            Wait(() => !session.HasRoomId, "tutorial exit");
            Check(!accounts.GetAccount("host123").hasCompletedTutorial, "cancel does not mark completed");
            ready = null;
            host.SendTutorialStart(1);
            Wait(() => ready?.step == 1, "tutorial retry");
            host.SendTutorialComplete();
            Wait(() => !session.HasRoomId && accounts.GetAccount("host123").hasCompletedTutorial, "tutorial completion");
            host.CreateRoom("新房间");
            Wait(() => accounts.GetConnection("host123").HasRoomId, "new room after restart");
        }
        finally
        {
            host.Disconnect();
            guest.Disconnect();
            viewer.Disconnect();
            UnityEngine.Object.DestroyImmediate(viewer.gameObject);
            server.StopServer();
            listener.Stop();
            UnityEngine.Object.DestroyImmediate(guest.gameObject);
            UnityEngine.Object.DestroyImmediate(root);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }
}
