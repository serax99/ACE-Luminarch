-- Luminarch: lessons. ACE's Professor of War Magic, who is now a vendor that sells the lessons 4500041 to 4500047. See Luminarch/LESSONS.md
DELETE FROM `weenie` WHERE `class_Id` = 53381;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (53381, 'ace53381-professorofwarmagic', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (53381, 1, 240, 0, 0)
     , (53381, 2, 200, 0, 0)
     , (53381, 3, 250, 0, 0)
     , (53381, 4, 200, 0, 0)
     , (53381, 5, 290, 0, 0)
     , (53381, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (53381, 1, 0, 0, 0, 296)
     , (53381, 3, 0, 0, 0, 396)
     , (53381, 5, 0, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (53381, 1, True)
     , (53381, 11, True)
     , (53381, 12, True)
     , (53381, 14, True)
     , (53381, 19, False)
     , (53381, 41, True)
     , (53381, 42, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (53381, 4, 4500041, -1, 0, 0, False)
     , (53381, 4, 4500042, -1, 0, 0, False)
     , (53381, 4, 4500043, -1, 0, 0, False)
     , (53381, 4, 4500044, -1, 0, 0, False)
     , (53381, 4, 4500045, -1, 0, 0, False)
     , (53381, 4, 4500046, -1, 0, 0, False)
     , (53381, 4, 4500047, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (53381, 1, 33554510)
     , (53381, 2, 150994945)
     , (53381, 3, 536870914)
     , (53381, 6, 67108990)
     , (53381, 7, 268436923)
     , (53381, 8, 100667446)
     , (53381, 9, 83890279)
     , (53381, 10, 83890306)
     , (53381, 11, 83890336)
     , (53381, 15, 67117079)
     , (53381, 16, 67110063)
     , (53381, 17, 67115901);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (53381, 12, 0.5)
     , (53381, 54, 3)
     , (53381, 37, 0)
     , (53381, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (53381, 1, 16)
     , (53381, 2, 31)
     , (53381, 3, 9)
     , (53381, 6, -1)
     , (53381, 7, -1)
     , (53381, 16, 32)
     , (53381, 25, 200)
     , (53381, 93, 6292504)
     , (53381, 95, 8)
     , (53381, 113, 2)
     , (53381, 133, 4)
     , (53381, 134, 16)
     , (53381, 188, 4)
     , (53381, 74, 0) /* MerchandiseItemTypes - it buys nothing */
     , (53381, 75, 0)
     , (53381, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (53381, 1, 'Professor of War Magic')
     , (53381, 5, 'Spell Instructor');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53381, 2, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'I can teach you all of the War spells in a given level. Choose as many levels as you like.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53381, 2, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'May this knowledge serve you well in battle.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53381, 5, 0.085, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435537);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53381, 5, 0.1, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435538);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53381, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435539);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53381, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435540);
