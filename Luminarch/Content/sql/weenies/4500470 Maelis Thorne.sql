-- Luminarch: Maelis Thorne in the Marketplace, who looks like Wren the Curious (40992). Using her gives the letter of the week (code), and giving her a trophy pays for it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500470;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500470, 'lum4500470-maelisthorne', 10, '2027-01-02 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500470, 1, 16)
     , (4500470, 2, 31)
     , (4500470, 6, -1)
     , (4500470, 7, -1)
     , (4500470, 16, 32)
     , (4500470, 25, 71)
     , (4500470, 93, 6292504)
     , (4500470, 95, 8)
     , (4500470, 113, 2)
     , (4500470, 133, 4)
     , (4500470, 134, 16)
     , (4500470, 188, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500470, 1, True)
     , (4500470, 8, True)
     , (4500470, 19, False)
     , (4500470, 39, True)
     , (4500470, 41, True)
     , (4500470, 42, True)
     , (4500470, 52, True)
     , (4500470, 82, True)
     , (4500470, 90, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500470, 54, 3.0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500470, 1, 'Maelis Thorne')
     , (4500470, 5, 'Keeper of Forgotten Places');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500470, 1, 33554510)
     , (4500470, 2, 150994945)
     , (4500470, 3, 536870914)
     , (4500470, 6, 67108990)
     , (4500470, 8, 100667446);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500470, 1, 212, 0, 0)
     , (4500470, 2, 170, 0, 0)
     , (4500470, 3, 120, 0, 0)
     , (4500470, 4, 195, 0, 0)
     , (4500470, 5, 230, 0, 0)
     , (4500470, 6, 230, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500470, 1, 0, 0, 0, 85)
     , (4500470, 3, 10, 0, 0, 180)
     , (4500470, 5, 0, 0, 0, 230);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500470, 2, 5852, 0, 2, 0.6, False);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500471);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'You came back. Not everyone I send does.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 10);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500472);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'My grandfather would have drawn a little star next to your name.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 25);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500473);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Listen to it. That was somebody, once. Thank you.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 60);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500474);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'One more place may sleep again.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 67);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500475);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'You came back. Not everyone I send does.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 73);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500476);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'My grandfather would have drawn a little star next to your name.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 80);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500477);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Listen to it. That was somebody, once. Thank you.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 87);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500478);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'One more place may sleep again.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 93);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500479);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'You came back. Not everyone I send does.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 100);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500480);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'My grandfather would have drawn a little star next to your name.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 107);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500481);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Listen to it. That was somebody, once. Thank you.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 113);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (4500470, 6, 1, 4500482);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'One more place may sleep again.', NULL, NULL)
     , (@parent_id, 2, 3, 0, 1, NULL, 4500100, 120);
