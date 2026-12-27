-- Luminarch: lessons. ACE's Professor of Creature Magic, who is now a vendor that sells the lessons 4500011 to 4500017. See Luminarch/LESSONS.md
DELETE FROM `weenie` WHERE `class_Id` = 53382;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (53382, 'ace53382-professorofcreaturemagic', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (53382, 1, 240, 0, 0)
     , (53382, 2, 200, 0, 0)
     , (53382, 3, 250, 0, 0)
     , (53382, 4, 200, 0, 0)
     , (53382, 5, 290, 0, 0)
     , (53382, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (53382, 1, 0, 0, 0, 296)
     , (53382, 3, 0, 0, 0, 396)
     , (53382, 5, 0, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (53382, 1, True)
     , (53382, 11, True)
     , (53382, 12, True)
     , (53382, 14, True)
     , (53382, 19, False)
     , (53382, 41, True)
     , (53382, 42, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (53382, 4, 4500011, -1, 0, 0, False)
     , (53382, 4, 4500012, -1, 0, 0, False)
     , (53382, 4, 4500013, -1, 0, 0, False)
     , (53382, 4, 4500014, -1, 0, 0, False)
     , (53382, 4, 4500015, -1, 0, 0, False)
     , (53382, 4, 4500016, -1, 0, 0, False)
     , (53382, 4, 4500017, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (53382, 1, 33554433)
     , (53382, 2, 150994945)
     , (53382, 3, 536870913)
     , (53382, 6, 67108990)
     , (53382, 7, 268436244)
     , (53382, 8, 100667446)
     , (53382, 9, 83890485)
     , (53382, 10, 83890558)
     , (53382, 11, 83890629)
     , (53382, 15, 67116987)
     , (53382, 16, 67109565)
     , (53382, 17, 67109560);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (53382, 12, 0)
     , (53382, 54, 3)
     , (53382, 37, 0)
     , (53382, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (53382, 1, 16)
     , (53382, 2, 31)
     , (53382, 3, 4)
     , (53382, 6, -1)
     , (53382, 7, -1)
     , (53382, 16, 32)
     , (53382, 25, 200)
     , (53382, 93, 6292504)
     , (53382, 95, 8)
     , (53382, 113, 1)
     , (53382, 133, 4)
     , (53382, 134, 16)
     , (53382, 188, 1)
     , (53382, 74, 0) /* MerchandiseItemTypes - it buys nothing */
     , (53382, 75, 0)
     , (53382, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (53382, 1, 'Professor of Creature Magic')
     , (53382, 5, 'Spell Instructor');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53382, 2, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'I can teach you all of the Creature spells in a given level. Choose as many levels as you like.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53382, 2, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'Use this power for good.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53382, 5, 0.085, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435537);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53382, 5, 0.1, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435538);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53382, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435539);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53382, 5, 0.2, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435540);
