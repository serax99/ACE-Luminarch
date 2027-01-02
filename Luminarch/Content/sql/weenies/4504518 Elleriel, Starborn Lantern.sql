-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 8. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504518;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504518, 'lum4504518-ellerielstarbornlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504518, 1, 410, 0, 0)
     , (4504518, 2, 500, 0, 0)
     , (4504518, 3, 500, 0, 0)
     , (4504518, 4, 410, 0, 0)
     , (4504518, 5, 490, 0, 0)
     , (4504518, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504518, 1, 27750, 0, 0, 28000)
     , (4504518, 3, 12000, 0, 0, 12500)
     , (4504518, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504518, 1, True)
     , (4504518, 6, True)
     , (4504518, 11, False)
     , (4504518, 12, True)
     , (4504518, 13, False)
     , (4504518, 14, True)
     , (4504518, 19, True)
     , (4504518, 50, True)
     , (4504518, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504518, 1, 33556955)
     , (4504518, 2, 150995087)
     , (4504518, 3, 536870985)
     , (4504518, 4, 805306368)
     , (4504518, 8, 100671332)
     , (4504518, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504518, 1, 5)
     , (4504518, 2, 0)
     , (4504518, 3, 0.9)
     , (4504518, 4, 5)
     , (4504518, 5, 1)
     , (4504518, 13, 0.9)
     , (4504518, 14, 1)
     , (4504518, 15, 1)
     , (4504518, 16, 0.9)
     , (4504518, 17, 10)
     , (4504518, 18, 1)
     , (4504518, 19, 1)
     , (4504518, 31, 12.5)
     , (4504518, 34, 1)
     , (4504518, 36, 1)
     , (4504518, 39, 1.43)
     , (4504518, 64, 0.8)
     , (4504518, 65, 0.8)
     , (4504518, 66, 0.6)
     , (4504518, 67, 0.5)
     , (4504518, 68, 0.8)
     , (4504518, 69, 0.5)
     , (4504518, 70, 0.5)
     , (4504518, 71, 1)
     , (4504518, 72, 1)
     , (4504518, 73, 1)
     , (4504518, 74, 1)
     , (4504518, 75, 1)
     , (4504518, 80, 3)
     , (4504518, 104, 10)
     , (4504518, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504518, 1, 16)
     , (4504518, 2, 20)
     , (4504518, 6, -1)
     , (4504518, 7, -1)
     , (4504518, 16, 1)
     , (4504518, 25, 720)
     , (4504518, 27, 0)
     , (4504518, 40, 2)
     , (4504518, 68, 9)
     , (4504518, 93, 1032)
     , (4504518, 133, 2)
     , (4504518, 307, 617);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504518, 6, 0, 2, 0, 3664, 0, 0)
     , (4504518, 7, 0, 2, 0, 3138, 0, 0)
     , (4504518, 13, 0, 2, 0, 4022, 0, 0)
     , (4504518, 15, 0, 2, 0, 1931, 0, 0)
     , (4504518, 20, 0, 2, 0, 300, 0, 0)
     , (4504518, 22, 0, 2, 0, 100, 0, 0)
     , (4504518, 24, 0, 2, 0, 300, 0, 0)
     , (4504518, 31, 0, 2, 0, 1851, 0, 0)
     , (4504518, 33, 0, 2, 0, 1851, 0, 0)
     , (4504518, 34, 0, 2, 0, 1851, 0, 0)
     , (4504518, 44, 0, 2, 0, 4022, 0, 0)
     , (4504518, 45, 0, 2, 0, 4022, 0, 0)
     , (4504518, 46, 0, 2, 0, 3992, 0, 0)
     , (4504518, 47, 0, 2, 0, 4090, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504518, 4451, 2.3)
     , (4504518, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504518, 1, 'Elleriel, Starborn Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504518, 0, 16, 60, 0.4, 820, 738, 820, 820, 738, 820, 820, 820, 820, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504518, 16, 16, 0, 0, 820, 738, 820, 820, 738, 820, 820, 820, 820, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504518, 17, 16, 60, 0.4, 820, 738, 820, 820, 738, 820, 820, 820, 820, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504518, 21, 16, 0, 0, 820, 738, 820, 820, 738, 820, 820, 820, 820, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
