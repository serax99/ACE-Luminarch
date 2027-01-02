-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 4. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504514;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504514, 'lum4504514-ellerielblazinglantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504514, 1, 400, 0, 0)
     , (4504514, 2, 500, 0, 0)
     , (4504514, 3, 500, 0, 0)
     , (4504514, 4, 350, 0, 0)
     , (4504514, 5, 490, 0, 0)
     , (4504514, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504514, 1, 8650, 0, 0, 8900)
     , (4504514, 3, 8000, 0, 0, 8500)
     , (4504514, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504514, 1, True)
     , (4504514, 6, True)
     , (4504514, 11, False)
     , (4504514, 12, True)
     , (4504514, 13, False)
     , (4504514, 14, True)
     , (4504514, 19, True)
     , (4504514, 50, True)
     , (4504514, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504514, 1, 33556955)
     , (4504514, 2, 150995087)
     , (4504514, 3, 536870985)
     , (4504514, 4, 805306368)
     , (4504514, 8, 100671332)
     , (4504514, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504514, 1, 5)
     , (4504514, 2, 0)
     , (4504514, 3, 0.9)
     , (4504514, 4, 5)
     , (4504514, 5, 1)
     , (4504514, 13, 0.9)
     , (4504514, 14, 1)
     , (4504514, 15, 1)
     , (4504514, 16, 0.9)
     , (4504514, 17, 10)
     , (4504514, 18, 1)
     , (4504514, 19, 1)
     , (4504514, 31, 12.5)
     , (4504514, 34, 1)
     , (4504514, 36, 1)
     , (4504514, 39, 1.43)
     , (4504514, 64, 0.8)
     , (4504514, 65, 0.8)
     , (4504514, 66, 0.6)
     , (4504514, 67, 0.5)
     , (4504514, 68, 0.8)
     , (4504514, 69, 0.5)
     , (4504514, 70, 0.5)
     , (4504514, 71, 1)
     , (4504514, 72, 1)
     , (4504514, 73, 1)
     , (4504514, 74, 1)
     , (4504514, 75, 1)
     , (4504514, 80, 3)
     , (4504514, 104, 10)
     , (4504514, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504514, 1, 16)
     , (4504514, 2, 20)
     , (4504514, 6, -1)
     , (4504514, 7, -1)
     , (4504514, 16, 1)
     , (4504514, 25, 445)
     , (4504514, 27, 0)
     , (4504514, 40, 2)
     , (4504514, 68, 9)
     , (4504514, 93, 1032)
     , (4504514, 133, 2)
     , (4504514, 307, 145);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504514, 6, 0, 2, 0, 1450, 0, 0)
     , (4504514, 7, 0, 2, 0, 1356, 0, 0)
     , (4504514, 13, 0, 2, 0, 1557, 0, 0)
     , (4504514, 15, 0, 2, 0, 810, 0, 0)
     , (4504514, 20, 0, 2, 0, 300, 0, 0)
     , (4504514, 22, 0, 2, 0, 100, 0, 0)
     , (4504514, 24, 0, 2, 0, 300, 0, 0)
     , (4504514, 31, 0, 2, 0, 643, 0, 0)
     , (4504514, 33, 0, 2, 0, 643, 0, 0)
     , (4504514, 34, 0, 2, 0, 643, 0, 0)
     , (4504514, 44, 0, 2, 0, 1557, 0, 0)
     , (4504514, 45, 0, 2, 0, 1557, 0, 0)
     , (4504514, 46, 0, 2, 0, 1524, 0, 0)
     , (4504514, 47, 0, 2, 0, 1632, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504514, 4451, 2.3)
     , (4504514, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504514, 1, 'Elleriel, Blazing Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504514, 0, 16, 176, 0.4, 580, 522, 580, 580, 522, 580, 580, 580, 580, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504514, 16, 16, 0, 0, 580, 522, 580, 580, 522, 580, 580, 580, 580, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504514, 17, 16, 176, 0.4, 580, 522, 580, 580, 522, 580, 580, 580, 580, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504514, 21, 16, 0, 0, 580, 522, 580, 580, 522, 580, 580, 580, 580, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
