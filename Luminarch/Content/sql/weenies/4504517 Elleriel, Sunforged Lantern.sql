-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 7. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504517;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504517, 'lum4504517-ellerielsunforgedlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504517, 1, 400, 0, 0)
     , (4504517, 2, 500, 0, 0)
     , (4504517, 3, 500, 0, 0)
     , (4504517, 4, 380, 0, 0)
     , (4504517, 5, 490, 0, 0)
     , (4504517, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504517, 1, 20750, 0, 0, 21000)
     , (4504517, 3, 11000, 0, 0, 11500)
     , (4504517, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504517, 1, True)
     , (4504517, 6, True)
     , (4504517, 11, False)
     , (4504517, 12, True)
     , (4504517, 13, False)
     , (4504517, 14, True)
     , (4504517, 19, True)
     , (4504517, 50, True)
     , (4504517, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504517, 1, 33556955)
     , (4504517, 2, 150995087)
     , (4504517, 3, 536870985)
     , (4504517, 4, 805306368)
     , (4504517, 8, 100671332)
     , (4504517, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504517, 1, 5)
     , (4504517, 2, 0)
     , (4504517, 3, 0.9)
     , (4504517, 4, 5)
     , (4504517, 5, 1)
     , (4504517, 13, 0.9)
     , (4504517, 14, 1)
     , (4504517, 15, 1)
     , (4504517, 16, 0.9)
     , (4504517, 17, 10)
     , (4504517, 18, 1)
     , (4504517, 19, 1)
     , (4504517, 31, 12.5)
     , (4504517, 34, 1)
     , (4504517, 36, 1)
     , (4504517, 39, 1.43)
     , (4504517, 64, 0.8)
     , (4504517, 65, 0.8)
     , (4504517, 66, 0.6)
     , (4504517, 67, 0.5)
     , (4504517, 68, 0.8)
     , (4504517, 69, 0.5)
     , (4504517, 70, 0.5)
     , (4504517, 71, 1)
     , (4504517, 72, 1)
     , (4504517, 73, 1)
     , (4504517, 74, 1)
     , (4504517, 75, 1)
     , (4504517, 80, 3)
     , (4504517, 104, 10)
     , (4504517, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504517, 1, 16)
     , (4504517, 2, 20)
     , (4504517, 6, -1)
     , (4504517, 7, -1)
     , (4504517, 16, 1)
     , (4504517, 25, 645)
     , (4504517, 27, 0)
     , (4504517, 40, 2)
     , (4504517, 68, 9)
     , (4504517, 93, 1032)
     , (4504517, 133, 2)
     , (4504517, 307, 463);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504517, 6, 0, 2, 0, 2983, 0, 0)
     , (4504517, 7, 0, 2, 0, 2594, 0, 0)
     , (4504517, 13, 0, 2, 0, 3267, 0, 0)
     , (4504517, 15, 0, 2, 0, 1588, 0, 0)
     , (4504517, 20, 0, 2, 0, 300, 0, 0)
     , (4504517, 22, 0, 2, 0, 100, 0, 0)
     , (4504517, 24, 0, 2, 0, 300, 0, 0)
     , (4504517, 31, 0, 2, 0, 1481, 0, 0)
     , (4504517, 33, 0, 2, 0, 1481, 0, 0)
     , (4504517, 34, 0, 2, 0, 1481, 0, 0)
     , (4504517, 44, 0, 2, 0, 3267, 0, 0)
     , (4504517, 45, 0, 2, 0, 3267, 0, 0)
     , (4504517, 46, 0, 2, 0, 3234, 0, 0)
     , (4504517, 47, 0, 2, 0, 3337, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504517, 4451, 2.3)
     , (4504517, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504517, 1, 'Elleriel, Sunforged Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504517, 0, 16, 77, 0.4, 760, 684, 760, 760, 684, 760, 760, 760, 760, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504517, 16, 16, 0, 0, 760, 684, 760, 760, 684, 760, 760, 760, 760, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504517, 17, 16, 77, 0.4, 760, 684, 760, 760, 684, 760, 760, 760, 760, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504517, 21, 16, 0, 0, 760, 684, 760, 760, 684, 760, 760, 760, 760, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
