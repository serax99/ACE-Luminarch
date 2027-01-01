-- Luminarch: augmentations. Edric Thornwell, who looks like Carlyle Wolnoth (43940) and takes Luminarch Coins. See Luminarch/AUGMENTATIONS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500009;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500009, 'lum4500009-augmentationgems', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500009, 1, 220, 0, 0)
     , (4500009, 2, 270, 0, 0)
     , (4500009, 3, 200, 0, 0)
     , (4500009, 4, 200, 0, 0)
     , (4500009, 5, 290, 0, 0)
     , (4500009, 6, 290, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500009, 1, 196, 0, 0, 331)
     , (4500009, 3, 196, 0, 0, 466)
     , (4500009, 5, 196, 0, 0, 486);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500009, 1, True)
     , (4500009, 19, False)
     , (4500009, 39, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500009, 2, 5852, 0, 5, 0, False)
     , (4500009, 4, 4500101, -1, 0, 0, False)
     , (4500009, 4, 4500131, -1, 0, 0, False)
     , (4500009, 4, 4500151, -1, 0, 0, False)
     , (4500009, 4, 4500171, -1, 0, 0, False)
     , (4500009, 4, 4500102, -1, 0, 0, False)
     , (4500009, 4, 4500132, -1, 0, 0, False)
     , (4500009, 4, 4500152, -1, 0, 0, False)
     , (4500009, 4, 4500172, -1, 0, 0, False)
     , (4500009, 4, 4500103, -1, 0, 0, False)
     , (4500009, 4, 4500133, -1, 0, 0, False)
     , (4500009, 4, 4500153, -1, 0, 0, False)
     , (4500009, 4, 4500173, -1, 0, 0, False)
     , (4500009, 4, 4500104, -1, 0, 0, False)
     , (4500009, 4, 4500134, -1, 0, 0, False)
     , (4500009, 4, 4500154, -1, 0, 0, False)
     , (4500009, 4, 4500174, -1, 0, 0, False)
     , (4500009, 4, 4500105, -1, 0, 0, False)
     , (4500009, 4, 4500135, -1, 0, 0, False)
     , (4500009, 4, 4500155, -1, 0, 0, False)
     , (4500009, 4, 4500175, -1, 0, 0, False)
     , (4500009, 4, 4500106, -1, 0, 0, False)
     , (4500009, 4, 4500136, -1, 0, 0, False)
     , (4500009, 4, 4500156, -1, 0, 0, False)
     , (4500009, 4, 4500176, -1, 0, 0, False)
     , (4500009, 4, 4500107, -1, 0, 0, False)
     , (4500009, 4, 4500137, -1, 0, 0, False)
     , (4500009, 4, 4500157, -1, 0, 0, False)
     , (4500009, 4, 4500177, -1, 0, 0, False)
     , (4500009, 4, 4500108, -1, 0, 0, False)
     , (4500009, 4, 4500138, -1, 0, 0, False)
     , (4500009, 4, 4500158, -1, 0, 0, False)
     , (4500009, 4, 4500178, -1, 0, 0, False)
     , (4500009, 4, 4500109, -1, 0, 0, False)
     , (4500009, 4, 4500139, -1, 0, 0, False)
     , (4500009, 4, 4500159, -1, 0, 0, False)
     , (4500009, 4, 4500179, -1, 0, 0, False)
     , (4500009, 4, 4500110, -1, 0, 0, False)
     , (4500009, 4, 4500140, -1, 0, 0, False)
     , (4500009, 4, 4500160, -1, 0, 0, False)
     , (4500009, 4, 4500180, -1, 0, 0, False)
     , (4500009, 4, 4500111, -1, 0, 0, False)
     , (4500009, 4, 4500141, -1, 0, 0, False)
     , (4500009, 4, 4500161, -1, 0, 0, False)
     , (4500009, 4, 4500181, -1, 0, 0, False)
     , (4500009, 4, 4500112, -1, 0, 0, False)
     , (4500009, 4, 4500142, -1, 0, 0, False)
     , (4500009, 4, 4500162, -1, 0, 0, False)
     , (4500009, 4, 4500182, -1, 0, 0, False)
     , (4500009, 4, 4500113, -1, 0, 0, False)
     , (4500009, 4, 4500143, -1, 0, 0, False)
     , (4500009, 4, 4500163, -1, 0, 0, False)
     , (4500009, 4, 4500183, -1, 0, 0, False);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500009, 1, 33554433)
     , (4500009, 2, 150994945)
     , (4500009, 3, 536870913)
     , (4500009, 6, 67108990)
     , (4500009, 8, 100667446)
     , (4500009, 57, 4500100);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500009, 54, 3)
     , (4500009, 37, 0)
     , (4500009, 38, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500009, 1, 16)
     , (4500009, 2, 31)
     , (4500009, 6, -1)
     , (4500009, 7, -1)
     , (4500009, 16, 32)
     , (4500009, 25, 250)
     , (4500009, 93, 2098200)
     , (4500009, 113, 1)
     , (4500009, 133, 4)
     , (4500009, 134, 16)
     , (4500009, 188, 1)
     , (4500009, 74, 0)
     , (4500009, 75, 0)
     , (4500009, 76, 0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500009, 1, 'Edric Thornwell')
     , (4500009, 5, 'Augmentation Gems');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500009, 2 /* Vendor */, 1, 1);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'I take nothing but Luminarch Coins. One gem is always enough for the next step, but it draws on your luminance too, and more so each time.');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `vendor_Type`)
VALUES (4500009, 2 /* Vendor */, 1, 4);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
VALUES (@parent_id, 0, 10 /* Tell */, 0, 1, 'Use a gem to feel its power. It shows you the cost before it takes anything. The larger ones raise you by 10, 50 or 100 at once.');
