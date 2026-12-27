-- Luminarch: lessons. ACE's Professor of Void Magic, who is now a vendor that sells the lessons 4500051 to 4500057. See Luminarch/LESSONS.md
DELETE FROM `weenie` WHERE `class_Id` = 53385;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (53385, 'ace53385-professorofvoidmagic', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (53385, 1, 240, 0, 0)
     , (53385, 2, 200, 0, 0)
     , (53385, 3, 250, 0, 0)
     , (53385, 4, 200, 0, 0)
     , (53385, 5, 290, 0, 0)
     , (53385, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (53385, 1, 0, 0, 0, 296)
     , (53385, 3, 0, 0, 0, 396)
     , (53385, 5, 0, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (53385, 1, True)
     , (53385, 11, True)
     , (53385, 12, True)
     , (53385, 14, True)
     , (53385, 19, False)
     , (53385, 41, True)
     , (53385, 42, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (53385, 4, 4500051, -1, 0, 0, False)
     , (53385, 4, 4500052, -1, 0, 0, False)
     , (53385, 4, 4500053, -1, 0, 0, False)
     , (53385, 4, 4500054, -1, 0, 0, False)
     , (53385, 4, 4500055, -1, 0, 0, False)
     , (53385, 4, 4500056, -1, 0, 0, False)
     , (53385, 4, 4500057, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (53385, 1, 33560944)
     , (53385, 2, 150995455)
     , (53385, 3, 536870914)
     , (53385, 6, 67108990)
     , (53385, 7, 268437422)
     , (53385, 8, 100667446)
     , (53385, 9, 83890277)
     , (53385, 10, 83890292)
     , (53385, 11, 83890354)
     , (53385, 15, 67117068)
     , (53385, 16, 67116854)
     , (53385, 17, 67116848);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (53385, 12, 0)
     , (53385, 54, 3)
     , (53385, 37, 0)
     , (53385, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (53385, 1, 16)
     , (53385, 2, 31)
     , (53385, 3, 39)
     , (53385, 6, -1)
     , (53385, 7, -1)
     , (53385, 16, 32)
     , (53385, 25, 200)
     , (53385, 93, 6292504)
     , (53385, 95, 8)
     , (53385, 113, 2)
     , (53385, 133, 4)
     , (53385, 134, 16)
     , (53385, 188, 5)
     , (53385, 74, 0) /* MerchandiseItemTypes - it buys nothing */
     , (53385, 75, 0)
     , (53385, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (53385, 1, 'Professor of Void Magic')
     , (53385, 5, 'Spell Instructor');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53385, 2, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'I can teach you all of the Void spells in a given level. Choose as many levels as you like.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (53385, 2, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10, 0, 1, 'From the Darkness there will be Light.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53385, 5, 0.085, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435537);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53385, 5, 0.1, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435538);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53385, 5, 0.15, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435539);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `style`, `substyle`)
VALUES (53385, 5, 0.2, 2147483709, 1090519043);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`)
VALUES (@parent_id, 0, 5, 0, 1, 268435540);
