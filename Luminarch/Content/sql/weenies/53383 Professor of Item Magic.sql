-- Luminarch: lessons. ACE's Professor of Item Magic, who is now a vendor that sells the lessons 4500021 to 4500027. See Luminarch/LESSONS.md
DELETE FROM `weenie` WHERE `class_Id` = 53383;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (53383, 'ace53383-professorofitemmagic', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (53383, 1, 240, 0, 0)
     , (53383, 2, 200, 0, 0)
     , (53383, 3, 250, 0, 0)
     , (53383, 4, 200, 0, 0)
     , (53383, 5, 290, 0, 0)
     , (53383, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (53383, 1, 0, 0, 0, 296)
     , (53383, 3, 0, 0, 0, 396)
     , (53383, 5, 0, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (53383, 1, True)
     , (53383, 11, True)
     , (53383, 12, True)
     , (53383, 14, True)
     , (53383, 19, False)
     , (53383, 41, True)
     , (53383, 42, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (53383, 4, 4500021, -1, 0, 0, False)
     , (53383, 4, 4500022, -1, 0, 0, False)
     , (53383, 4, 4500023, -1, 0, 0, False)
     , (53383, 4, 4500024, -1, 0, 0, False)
     , (53383, 4, 4500025, -1, 0, 0, False)
     , (53383, 4, 4500026, -1, 0, 0, False)
     , (53383, 4, 4500027, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (53383, 1, 33554433)
     , (53383, 2, 150994945)
     , (53383, 3, 536870913)
     , (53383, 6, 67108990)
     , (53383, 7, 268435855)
     , (53383, 8, 100667446)
     , (53383, 9, 83890480)
     , (53383, 10, 83890530)
     , (53383, 11, 83890620)
     , (53383, 15, 67117071)
     , (53383, 16, 67110063)
     , (53383, 17, 67109554);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (53383, 12, 0)
     , (53383, 54, 3)
     , (53383, 37, 0)
     , (53383, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (53383, 1, 16)
     , (53383, 2, 31)
     , (53383, 3, 18)
     , (53383, 6, -1)
     , (53383, 7, -1)
     , (53383, 16, 32)
     , (53383, 25, 200)
     , (53383, 93, 6292504)
     , (53383, 95, 8)
     , (53383, 113, 1)
     , (53383, 133, 4)
     , (53383, 134, 16)
     , (53383, 188, 2)
     , (53383, 74, 0) /* MerchandiseItemTypes - it buys nothing */
     , (53383, 75, 0)
     , (53383, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (53383, 1, 'Professor of Item Magic')
     , (53383, 5, 'Spell Instructor');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53383, 2, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'I can teach you all of the Item spells in a given level. Choose as many levels as you like.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53383, 2, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'And don\'t forget to buff those under clothes.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53383, 5, 0.085, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435537);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53383, 5, 0.1, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435538);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53383, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435539);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53383, 5, 0.2, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435540);
