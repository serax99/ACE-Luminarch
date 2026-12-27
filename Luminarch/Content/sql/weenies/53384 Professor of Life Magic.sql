-- Luminarch: lessons. ACE's Professor of Life Magic, who is now a vendor that sells the lessons 4500031 to 4500037. See Luminarch/LESSONS.md
DELETE FROM `weenie` WHERE `class_Id` = 53384;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (53384, 'ace53384-professoroflifemagic', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (53384, 1, 240, 0, 0)
     , (53384, 2, 200, 0, 0)
     , (53384, 3, 250, 0, 0)
     , (53384, 4, 200, 0, 0)
     , (53384, 5, 290, 0, 0)
     , (53384, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (53384, 1, 0, 0, 0, 296)
     , (53384, 3, 0, 0, 0, 396)
     , (53384, 5, 0, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (53384, 1, True)
     , (53384, 11, True)
     , (53384, 12, True)
     , (53384, 14, True)
     , (53384, 19, False)
     , (53384, 41, True)
     , (53384, 42, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (53384, 4, 4500031, -1, 0, 0, False)
     , (53384, 4, 4500032, -1, 0, 0, False)
     , (53384, 4, 4500033, -1, 0, 0, False)
     , (53384, 4, 4500034, -1, 0, 0, False)
     , (53384, 4, 4500035, -1, 0, 0, False)
     , (53384, 4, 4500036, -1, 0, 0, False)
     , (53384, 4, 4500037, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (53384, 1, 33554510)
     , (53384, 2, 150994945)
     , (53384, 3, 536870914)
     , (53384, 6, 67108990)
     , (53384, 7, 268435864)
     , (53384, 8, 100667446)
     , (53384, 9, 83890264)
     , (53384, 10, 83890287)
     , (53384, 11, 83890348)
     , (53384, 15, 67116999)
     , (53384, 16, 67110063)
     , (53384, 17, 67110052);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (53384, 12, 0.236)
     , (53384, 54, 3)
     , (53384, 37, 0)
     , (53384, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (53384, 1, 16)
     , (53384, 2, 31)
     , (53384, 3, 17)
     , (53384, 6, -1)
     , (53384, 7, -1)
     , (53384, 16, 32)
     , (53384, 25, 200)
     , (53384, 93, 6292504)
     , (53384, 95, 8)
     , (53384, 113, 2)
     , (53384, 133, 4)
     , (53384, 134, 16)
     , (53384, 188, 3)
     , (53384, 74, 0) /* MerchandiseItemTypes - it buys nothing */
     , (53384, 75, 0)
     , (53384, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (53384, 1, 'Professor of Life Magic')
     , (53384, 5, 'Spell Instructor');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53384, 2, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'I can teach you all of the Life spells in a given level. Choose as many levels as you like.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53384, 2, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'May this knowledge allow you to heal this world.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53384, 5, 0.085, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435537);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53384, 5, 0.1, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435538);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53384, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435539);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53384, 5, 0.2, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435540);
