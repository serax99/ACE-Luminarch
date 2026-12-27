-- Luminarch: augmentations. Rafiq al-Nadim, who looks like Absalom Sarraf (43910) and takes MMDs, or pyreals from the bank. See Luminarch/AUGMENTATIONS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500008;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500008, 'lum4500008-coinexchanger', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500008, 1, 220, 0, 0)
     , (4500008, 2, 270, 0, 0)
     , (4500008, 3, 200, 0, 0)
     , (4500008, 4, 200, 0, 0)
     , (4500008, 5, 290, 0, 0)
     , (4500008, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500008, 1, 196, 0, 0, 331)
     , (4500008, 3, 196, 0, 0, 466)
     , (4500008, 5, 196, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500008, 1, True)
     , (4500008, 19, False)
     , (4500008, 39, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500008, 2, 130, 0, 88, 0.4, False)
     , (4500008, 2, 25661, 0, 4, 0, False)
     , (4500008, 2, 25645, 0, 4, 0, False)
     , (4500008, 2, 25641, 0, 4, 0, False)
     , (4500008, 2, 25651, 0, 4, 0, False)
     , (4500008, 4, 4500100, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500008, 1, 33554433)
     , (4500008, 2, 150994945)
     , (4500008, 3, 536870913)
     , (4500008, 6, 67108990)
     , (4500008, 8, 100667446)
     , (4500008, 57, 20630);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500008, 54, 3)
     , (4500008, 37, 0)
     , (4500008, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500008, 1, 16)
     , (4500008, 2, 31)
     , (4500008, 6, -1)
     , (4500008, 7, -1)
     , (4500008, 16, 32)
     , (4500008, 25, 250)
     , (4500008, 93, 2098200)
     , (4500008, 113, 1)
     , (4500008, 133, 4)
     , (4500008, 134, 16)
     , (4500008, 188, 2)
     , (4500008, 74, 0)
     , (4500008, 75, 0)
     , (4500008, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500008, 1, 'Rafiq al-Nadim')
     , (4500008, 5, 'Coin Exchanger');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500008, 2 /* Vendor */, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'My coins are four notes of 250,000 each. If you carry too few notes, I take the rest from your bank.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500008, 2 /* Vendor */, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'A fine trade. I never buy them back, so spend them well.');
