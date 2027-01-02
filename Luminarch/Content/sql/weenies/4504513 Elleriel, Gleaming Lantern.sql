-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 3. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504513;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504513, 'lum4504513-ellerielgleaminglantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504513, 1, 400, 0, 0)
     , (4504513, 2, 500, 0, 0)
     , (4504513, 3, 500, 0, 0)
     , (4504513, 4, 350, 0, 0)
     , (4504513, 5, 490, 0, 0)
     , (4504513, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504513, 1, 7250, 0, 0, 7500)
     , (4504513, 3, 7000, 0, 0, 7500)
     , (4504513, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504513, 1, True)
     , (4504513, 6, True)
     , (4504513, 11, False)
     , (4504513, 12, True)
     , (4504513, 13, False)
     , (4504513, 14, True)
     , (4504513, 19, True)
     , (4504513, 50, True)
     , (4504513, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504513, 1, 33556955)
     , (4504513, 2, 150995087)
     , (4504513, 3, 536870985)
     , (4504513, 4, 805306368)
     , (4504513, 8, 100671332)
     , (4504513, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504513, 1, 5)
     , (4504513, 2, 0)
     , (4504513, 3, 0.9)
     , (4504513, 4, 5)
     , (4504513, 5, 1)
     , (4504513, 13, 0.9)
     , (4504513, 14, 1)
     , (4504513, 15, 1)
     , (4504513, 16, 0.9)
     , (4504513, 17, 10)
     , (4504513, 18, 1)
     , (4504513, 19, 1)
     , (4504513, 31, 12.5)
     , (4504513, 34, 1)
     , (4504513, 36, 1)
     , (4504513, 39, 1.43)
     , (4504513, 64, 0.8)
     , (4504513, 65, 0.8)
     , (4504513, 66, 0.6)
     , (4504513, 67, 0.5)
     , (4504513, 68, 0.8)
     , (4504513, 69, 0.5)
     , (4504513, 70, 0.5)
     , (4504513, 71, 1)
     , (4504513, 72, 1)
     , (4504513, 73, 1)
     , (4504513, 74, 1)
     , (4504513, 75, 1)
     , (4504513, 80, 3)
     , (4504513, 104, 10)
     , (4504513, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504513, 1, 16)
     , (4504513, 2, 20)
     , (4504513, 6, -1)
     , (4504513, 7, -1)
     , (4504513, 16, 1)
     , (4504513, 25, 395)
     , (4504513, 27, 0)
     , (4504513, 40, 2)
     , (4504513, 68, 9)
     , (4504513, 93, 1032)
     , (4504513, 133, 2)
     , (4504513, 307, 116);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504513, 6, 0, 2, 0, 1134, 0, 0)
     , (4504513, 7, 0, 2, 0, 1105, 0, 0)
     , (4504513, 13, 0, 2, 0, 1206, 0, 0)
     , (4504513, 15, 0, 2, 0, 653, 0, 0)
     , (4504513, 20, 0, 2, 0, 300, 0, 0)
     , (4504513, 22, 0, 2, 0, 100, 0, 0)
     , (4504513, 24, 0, 2, 0, 300, 0, 0)
     , (4504513, 31, 0, 2, 0, 471, 0, 0)
     , (4504513, 33, 0, 2, 0, 471, 0, 0)
     , (4504513, 34, 0, 2, 0, 471, 0, 0)
     , (4504513, 44, 0, 2, 0, 1206, 0, 0)
     , (4504513, 45, 0, 2, 0, 1206, 0, 0)
     , (4504513, 46, 0, 2, 0, 1172, 0, 0)
     , (4504513, 47, 0, 2, 0, 1281, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504513, 4451, 2.3)
     , (4504513, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504513, 1, 'Elleriel, Gleaming Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504513, 0, 16, 199, 0.4, 520, 468, 520, 520, 468, 520, 520, 520, 520, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504513, 16, 16, 0, 0, 520, 468, 520, 520, 468, 520, 520, 520, 520, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504513, 17, 16, 199, 0.4, 520, 468, 520, 520, 468, 520, 520, 520, 520, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504513, 21, 16, 0, 0, 520, 468, 520, 520, 468, 520, 520, 520, 520, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
