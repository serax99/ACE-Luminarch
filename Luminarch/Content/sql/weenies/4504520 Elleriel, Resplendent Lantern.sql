-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 10. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504520;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504520, 'lum4504520-ellerielresplendentlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504520, 1, 470, 0, 0)
     , (4504520, 2, 500, 0, 0)
     , (4504520, 3, 500, 0, 0)
     , (4504520, 4, 470, 0, 0)
     , (4504520, 5, 490, 0, 0)
     , (4504520, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504520, 1, 54750, 0, 0, 55000)
     , (4504520, 3, 14000, 0, 0, 14500)
     , (4504520, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504520, 1, True)
     , (4504520, 6, True)
     , (4504520, 11, False)
     , (4504520, 12, True)
     , (4504520, 13, False)
     , (4504520, 14, True)
     , (4504520, 19, True)
     , (4504520, 50, True)
     , (4504520, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504520, 1, 33556955)
     , (4504520, 2, 150995087)
     , (4504520, 3, 536870985)
     , (4504520, 4, 805306368)
     , (4504520, 8, 100671332)
     , (4504520, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504520, 1, 5)
     , (4504520, 2, 0)
     , (4504520, 3, 0.9)
     , (4504520, 4, 5)
     , (4504520, 5, 1)
     , (4504520, 13, 0.9)
     , (4504520, 14, 1)
     , (4504520, 15, 1)
     , (4504520, 16, 0.9)
     , (4504520, 17, 10)
     , (4504520, 18, 1)
     , (4504520, 19, 1)
     , (4504520, 31, 12.5)
     , (4504520, 34, 1)
     , (4504520, 36, 1)
     , (4504520, 39, 1.76)
     , (4504520, 64, 0.8)
     , (4504520, 65, 0.8)
     , (4504520, 66, 0.6)
     , (4504520, 67, 0.5)
     , (4504520, 68, 0.8)
     , (4504520, 69, 0.5)
     , (4504520, 70, 0.5)
     , (4504520, 71, 1)
     , (4504520, 72, 1)
     , (4504520, 73, 1)
     , (4504520, 74, 1)
     , (4504520, 75, 1)
     , (4504520, 80, 3)
     , (4504520, 104, 10)
     , (4504520, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504520, 1, 16)
     , (4504520, 2, 20)
     , (4504520, 6, -1)
     , (4504520, 7, -1)
     , (4504520, 16, 1)
     , (4504520, 25, 870)
     , (4504520, 27, 0)
     , (4504520, 40, 2)
     , (4504520, 68, 9)
     , (4504520, 93, 1032)
     , (4504520, 133, 2)
     , (4504520, 307, 1049);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504520, 6, 0, 2, 0, 5455, 0, 0)
     , (4504520, 7, 0, 2, 0, 4578, 0, 0)
     , (4504520, 13, 0, 2, 0, 5976, 0, 0)
     , (4504520, 15, 0, 2, 0, 2839, 0, 0)
     , (4504520, 20, 0, 2, 0, 300, 0, 0)
     , (4504520, 22, 0, 2, 0, 100, 0, 0)
     , (4504520, 24, 0, 2, 0, 300, 0, 0)
     , (4504520, 31, 0, 2, 0, 2802, 0, 0)
     , (4504520, 33, 0, 2, 0, 2802, 0, 0)
     , (4504520, 34, 0, 2, 0, 2802, 0, 0)
     , (4504520, 44, 0, 2, 0, 5976, 0, 0)
     , (4504520, 45, 0, 2, 0, 5976, 0, 0)
     , (4504520, 46, 0, 2, 0, 5966, 0, 0)
     , (4504520, 47, 0, 2, 0, 6054, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504520, 4451, 2.3)
     , (4504520, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504520, 1, 'Elleriel, Resplendent Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504520, 0, 16, 37, 0.4, 940, 846, 940, 940, 846, 940, 940, 940, 940, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504520, 16, 16, 0, 0, 940, 846, 940, 940, 846, 940, 940, 940, 940, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504520, 17, 16, 37, 0.4, 940, 846, 940, 940, 846, 940, 940, 940, 940, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504520, 21, 16, 0, 0, 940, 846, 940, 940, 846, 940, 940, 940, 940, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
