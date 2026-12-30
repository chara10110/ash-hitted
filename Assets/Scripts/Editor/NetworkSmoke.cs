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

    public static void Run()
    {
        CheckScene();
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
