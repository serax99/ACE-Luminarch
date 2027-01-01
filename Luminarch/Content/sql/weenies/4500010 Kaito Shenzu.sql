-- Luminarch: coin shop. Kaito Shenzu, who takes Luminarch Coins. Property 45003 has the prices. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500010;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500010, 'lum4500010-coinshop', 12, '2027-01-01 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500010, 1, 16)
     , (4500010, 2, 31)
     , (4500010, 6, -1)
     , (4500010, 7, -1)
     , (4500010, 16, 32)
     , (4500010, 25, 250)
     , (4500010, 74, 0)
     , (4500010, 75, 0)
     , (4500010, 76, 0)
     , (4500010, 93, 2098200)
     , (4500010, 113, 1)
     , (4500010, 133, 4)
     , (4500010, 134, 16)
     , (4500010, 188, 3);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500010, 1, True)
     , (4500010, 19, False)
     , (4500010, 39, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500010, 37, 0)
     , (4500010, 38, 1)
     , (4500010, 54, 3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500010, 1, 'Kaito Shenzu')
     , (4500010, 5, 'Rare Goods')
     , (4500010, 45003, '36619-36628=250,4500450=250,36634-36636=100,4500440-4500449=10,30092=50,30093=50,30253=500,30254=1000,30250=10,30252=10,30251=10,30107=10,30109=10,30108=10,20986=5,20985=5,20988=5,21042=5,20994=5,20989=5,21050=5,21065=5,20993=5,20980=5,20981=5,20982=5,20983=5,20991=5,20995=5,21061=5,20984=5,20990=5,20987=5,21062=5,21045=5,21077=5,21076=5,21047=5,21067=5,21080=5,21055=5,21059=5,21073=5,21034=5,21038=5,21041=5,21043=5,21044=5,21053=5,21057=5,21058=5,21060=5,21070=5,21071=5,21078=5,21035=5,21046=5,21052=5,21068=5,21072=5,21074=5');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500010, 1, 33554433)
     , (4500010, 2, 150994945)
     , (4500010, 3, 536870913)
     , (4500010, 6, 67108990)
     , (4500010, 8, 100667446)
     , (4500010, 57, 4500100);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500010, 1, 220, 0, 0)
     , (4500010, 2, 270, 0, 0)
     , (4500010, 3, 200, 0, 0)
     , (4500010, 4, 200, 0, 0)
     , (4500010, 5, 290, 0, 0)
     , (4500010, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500010, 1, 196, 0, 0, 331)
     , (4500010, 3, 196, 0, 0, 466)
     , (4500010, 5, 196, 0, 0, 486);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500010, 2, 130, 0, 13, 0.4, False)
     , (4500010, 2, 25661, 0, 13, 0, False)
     , (4500010, 2, 25645, 0, 13, 0, False)
     , (4500010, 2, 25641, 0, 13, 0, False)
     , (4500010, 2, 25651, 0, 13, 0, False)
     , (4500010, 4, 36619, -1, 0, 0, False)
     , (4500010, 4, 36620, -1, 0, 0, False)
     , (4500010, 4, 36621, -1, 0, 0, False)
     , (4500010, 4, 36622, -1, 0, 0, False)
     , (4500010, 4, 36623, -1, 0, 0, False)
     , (4500010, 4, 36624, -1, 0, 0, False)
     , (4500010, 4, 36625, -1, 0, 0, False)
     , (4500010, 4, 36626, -1, 0, 0, False)
     , (4500010, 4, 36627, -1, 0, 0, False)
     , (4500010, 4, 36628, -1, 0, 0, False)
     , (4500010, 4, 4500450, -1, 0, 0, False)
     , (4500010, 4, 36634, -1, 0, 0, False)
     , (4500010, 4, 36635, -1, 0, 0, False)
     , (4500010, 4, 36636, -1, 0, 0, False)
     , (4500010, 4, 20986, -1, 0, 0, False)
     , (4500010, 4, 20985, -1, 0, 0, False)
     , (4500010, 4, 20988, -1, 0, 0, False)
     , (4500010, 4, 21042, -1, 0, 0, False)
     , (4500010, 4, 20994, -1, 0, 0, False)
     , (4500010, 4, 20989, -1, 0, 0, False)
     , (4500010, 4, 21050, -1, 0, 0, False)
     , (4500010, 4, 21065, -1, 0, 0, False)
     , (4500010, 4, 20993, -1, 0, 0, False)
     , (4500010, 4, 20980, -1, 0, 0, False)
     , (4500010, 4, 20981, -1, 0, 0, False)
     , (4500010, 4, 20982, -1, 0, 0, False)
     , (4500010, 4, 20983, -1, 0, 0, False)
     , (4500010, 4, 20991, -1, 0, 0, False)
     , (4500010, 4, 20995, -1, 0, 0, False)
     , (4500010, 4, 21061, -1, 0, 0, False)
     , (4500010, 4, 20984, -1, 0, 0, False)
     , (4500010, 4, 20990, -1, 0, 0, False)
     , (4500010, 4, 20987, -1, 0, 0, False)
     , (4500010, 4, 21062, -1, 0, 0, False)
     , (4500010, 4, 21045, -1, 0, 0, False)
     , (4500010, 4, 21077, -1, 0, 0, False)
     , (4500010, 4, 21076, -1, 0, 0, False)
     , (4500010, 4, 21047, -1, 0, 0, False)
     , (4500010, 4, 21067, -1, 0, 0, False)
     , (4500010, 4, 21080, -1, 0, 0, False)
     , (4500010, 4, 21055, -1, 0, 0, False)
     , (4500010, 4, 21059, -1, 0, 0, False)
     , (4500010, 4, 21073, -1, 0, 0, False)
     , (4500010, 4, 21034, -1, 0, 0, False)
     , (4500010, 4, 21038, -1, 0, 0, False)
     , (4500010, 4, 21041, -1, 0, 0, False)
     , (4500010, 4, 21043, -1, 0, 0, False)
     , (4500010, 4, 21044, -1, 0, 0, False)
     , (4500010, 4, 21053, -1, 0, 0, False)
     , (4500010, 4, 21057, -1, 0, 0, False)
     , (4500010, 4, 21058, -1, 0, 0, False)
     , (4500010, 4, 21060, -1, 0, 0, False)
     , (4500010, 4, 21070, -1, 0, 0, False)
     , (4500010, 4, 21071, -1, 0, 0, False)
     , (4500010, 4, 21078, -1, 0, 0, False)
     , (4500010, 4, 21035, -1, 0, 0, False)
     , (4500010, 4, 21046, -1, 0, 0, False)
     , (4500010, 4, 21052, -1, 0, 0, False)
     , (4500010, 4, 21068, -1, 0, 0, False)
     , (4500010, 4, 21072, -1, 0, 0, False)
     , (4500010, 4, 21074, -1, 0, 0, False)
     , (4500010, 4, 4500440, -1, 0, 0, False)
     , (4500010, 4, 4500441, -1, 0, 0, False)
     , (4500010, 4, 4500442, -1, 0, 0, False)
     , (4500010, 4, 4500443, -1, 0, 0, False)
     , (4500010, 4, 4500444, -1, 0, 0, False)
     , (4500010, 4, 4500445, -1, 0, 0, False)
     , (4500010, 4, 4500446, -1, 0, 0, False)
     , (4500010, 4, 4500447, -1, 0, 0, False)
     , (4500010, 4, 4500448, -1, 0, 0, False)
     , (4500010, 4, 4500449, -1, 0, 0, False)
     , (4500010, 4, 30092, -1, 0, 0, False)
     , (4500010, 4, 30093, -1, 0, 0, False)
     , (4500010, 4, 30253, -1, 0, 0, False)
     , (4500010, 4, 30254, -1, 0, 0, False)
     , (4500010, 4, 30250, -1, 0, 0, False)
     , (4500010, 4, 30252, -1, 0, 0, False)
     , (4500010, 4, 30251, -1, 0, 0, False)
     , (4500010, 4, 30107, -1, 0, 0, False)
     , (4500010, 4, 30109, -1, 0, 0, False)
     , (4500010, 4, 30108, -1, 0, 0, False);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500010, 2 /* Vendor */, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'Salvage that never fails, packs without a bottom, and a few things that you will not find twice. I take nothing but Luminarch Coins.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500010, 2 /* Vendor */, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'May it serve you well. I do not take things back.');
