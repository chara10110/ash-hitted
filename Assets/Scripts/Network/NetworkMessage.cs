using System;
using System.Collections.Generic;

[Serializable]
public class NetworkMessage
{
    public const string TYPE_REGISTER = "register";
    public const string TYPE_REGISTER_RESULT = "register_result";
    public const string TYPE_LOGIN = "login";
    public const string TYPE_LOGIN_RESULT = "login_result";
    public const string TYPE_CHAT = "chat";
    public const string TYPE_CHAT_BROADCAST = "chat_broadcast";
    public const string TYPE_PLAYER_JOINED = "player_joined";
    public const string TYPE_PLAYER_LEFT = "player_left";
    public const string TYPE_PING = "ping";
    public const string TYPE_PONG = "pong";
    public const string TYPE_ACK = "ack";
    public const string TYPE_ERROR = "error";

    public const string TYPE_CREATE_ROOM = "create_room";
    public const string TYPE_CREATE_ROOM_RESULT = "create_room_result";
    public const string TYPE_JOIN_ROOM = "join_room";
    public const string TYPE_JOIN_ROOM_RESULT = "join_room_result";
    public const string TYPE_LEAVE_ROOM = "leave_room";
    public const string TYPE_SPECTATE_ROOM = "spectate_room";
    public const string TYPE_SPECTATE_ROOM_RESULT = "spectate_room_result";
    public const string TYPE_ROOM_LIST_REQUEST = "room_list_request";
    public const string TYPE_ROOM_LIST_DATA = "room_list_data";
    public const string TYPE_ROOM_UPDATE = "room_update";

    public const string TYPE_GAME_START_REQUEST = "game_start_request";
    public const string TYPE_GAME_INITIAL_DRAW = "game_initial_draw";
    public const string TYPE_GAME_INITIAL_SELECT = "game_initial_select";
    public const string TYPE_GAME_START = "game_start";
    public const string TYPE_GAME_TURN_START = "game_turn_start";
    public const string TYPE_GAME_PLAY_CARD = "game_play_card";
    public const string TYPE_GAME_CONFIRM_REQUEST = "game_confirm_request";
    public const string TYPE_GAME_CONFIRM_PLAY = "game_confirm_play";
    public const string TYPE_GAME_RESOLVE = "game_resolve";
    public const string TYPE_GAME_END_TURN = "game_end_turn";
    public const string TYPE_GAME_STATE_UPDATE = "game_state_update";
    public const string TYPE_GAME_END = "game_end";
    public const string TYPE_GAME_CHOICE_REQUEST = "game_choice_request";
    public const string TYPE_GAME_CHOICE_SELECT = "game_choice_select";
    public const string TYPE_GAME_RESPOND = "game_respond";
    public const string TYPE_GAME_DISCARD_SELECT = "game_discard_select";
    public const string TYPE_GAME_PROJECTION_SELECT = "game_projection_select";
    public const string TYPE_GAME_RESPONSE_INFO = "game_response_info";
    public const string TYPE_GAME_NO_RESPONSE = "game_no_response";
    public const string TYPE_GAME_RESPONSE_ACK = "game_response_ack";
    public const string TYPE_GAME_RESOLVE_COMPLETE = "game_resolve_complete";
    public const string TYPE_GAME_END_TURN_REQUEST = "game_end_turn_request";
    public const string TYPE_GAME_PLAY_CARD_REQUEST = "game_play_card_request";
    public const string TYPE_GAME_SITUATION_CHANGE = "game_situation_change";
    public const string TYPE_GAME_SITUATION_DRAW = "game_situation_draw";
    public const string TYPE_GAME_SITUATION_SELECT = "game_situation_select";
    public const string TYPE_GAME_DIVINATION_SELECT = "game_divination_select";
    public const string TYPE_GAME_FIFTYFIFTY_REVEAL = "game_fiftyfifty_reveal";
    public const string TYPE_GAME_FIFTYFIFTY_SELECT = "game_fiftyfifty_select";
    public const string TYPE_GAME_DECK_SELECT = "game_deck_select";
    public const string TYPE_GAME_FORFEIT = "game_forfeit";
    public const string TYPE_CHANGE_NAME = "change_name";
    public const string TYPE_CHANGE_NAME_RESULT = "change_name_result";
    public const string TYPE_INITIAL_SELECT_CONFIRM = "initial_select_confirm";
    public const string TYPE_INITIAL_SELECT_OPPONENT_DONE = "initial_select_opponent_done";
    public const string TYPE_IRON_CONFIG = "iron_config";
    public const string TYPE_IRON_CONFIG_LOAD = "iron_config_load";
    public const string TYPE_IRON_CONFIGS_DATA = "iron_configs_data";
    public const string TYPE_READY = "ready";
    public const string TYPE_UNREADY = "unready";
    public const string TYPE_READY_STATUS = "ready_status";
    public const string TYPE_CONFIG_INDEX_SELECT = "config_index_select";

    public string type;
    public string account;
    public string password;
    public bool success;
    public string msg;
    public int playerId;
    public string playerName;
    public string content;
    public int seq;

    public int roomId;
    public string roomName;
    public string hostName;
    public int playerCount;
    public int maxPlayers;
    public List<string> playerNames;
    public string data;
    public int situation;
    public bool isRejoin;
    public int opponentHandCount;
    public string ironConfigsData;
    public int lastSelectedConfigIndex;

    public int gameId;
    public int cardId;
    public int handIndex;
    public int[] handIndices;
    public int targetPlayerId;
    public int turnPlayerId;
    public int choiceIndex;
    public bool isRespond;
    public Dictionary<string, bool> readyStatus;
}
