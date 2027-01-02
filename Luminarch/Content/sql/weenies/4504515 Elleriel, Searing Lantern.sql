-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 5. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504515;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504515, 'lum4504515-ellerielsearinglantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504515, 1, 400, 0, 0)
     , (4504515, 2, 500, 0, 0)
     , (4504515, 3, 500, 0, 0)
     , (4504515, 4, 350, 0, 0)
     , (4504515, 5, 490, 0, 0)
     , (4504515, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504515, 1, 9650, 0, 0, 9900)
     , (4504515, 3, 9000, 0, 0, 9500)
     , (4504515, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504515, 1, True)
     , (4504515, 6, True)
     , (4504515, 11, False)
     , (4504515, 12, True)
     , (4504515, 13, False)
     , (4504515, 14, True)
     , (4504515, 19, True)
     , (4504515, 50, True)
     , (4504515, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504515, 1, 33556955)
     , (4504515, 2, 150995087)
     , (4504515, 3, 536870985)
     , (4504515, 4, 805306368)
     , (4504515, 8, 100671332)
     , (4504515, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504515, 1, 5)
     , (4504515, 2, 0)
     , (4504515, 3, 0.9)
     , (4504515, 4, 5)
     , (4504515, 5, 1)
     , (4504515, 13, 0.9)
     , (4504515, 14, 1)
     , (4504515, 15, 1)
     , (4504515, 16, 0.9)
     , (4504515, 17, 10)
     , (4504515, 18, 1)
     , (4504515, 19, 1)
     , (4504515, 31, 12.5)
     , (4504515, 34, 1)
     , (4504515, 36, 1)
     , (4504515, 39, 1.43)
     , (4504515, 64, 0.8)
     , (4504515, 65, 0.8)
     , (4504515, 66, 0.6)
     , (4504515, 67, 0.5)
     , (4504515, 68, 0.8)
     , (4504515, 69, 0.5)
     , (4504515, 70, 0.5)
     , (4504515, 71, 1)
     , (4504515, 72, 1)
     , (4504515, 73, 1)
     , (4504515, 74, 1)
     , (4504515, 75, 1)
     , (4504515, 80, 3)
     , (4504515, 104, 10)
     , (4504515, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504515, 1, 16)
     , (4504515, 2, 20)
     , (4504515, 6, -1)
     , (4504515, 7, -1)
     , (4504515, 16, 1)
     , (4504515, 25, 495)
     , (4504515, 27, 0)
     , (4504515, 40, 2)
     , (4504515, 68, 9)
     , (4504515, 93, 1032)
     , (4504515, 133, 2)
     , (4504515, 307, 220);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504515, 6, 0, 2, 0, 1842, 0, 0)
     , (4504515, 7, 0, 2, 0, 1680, 0, 0)
     , (4504515, 13, 0, 2, 0, 1991, 0, 0)
     , (4504515, 15, 0, 2, 0, 1013, 0, 0)
     , (4504515, 20, 0, 2, 0, 300, 0, 0)
     , (4504515, 22, 0, 2, 0, 100, 0, 0)
     , (4504515, 24, 0, 2, 0, 300, 0, 0)
     , (4504515, 31, 0, 2, 0, 856, 0, 0)
     , (4504515, 33, 0, 2, 0, 856, 0, 0)
     , (4504515, 34, 0, 2, 0, 856, 0, 0)
     , (4504515, 44, 0, 2, 0, 1991, 0, 0)
     , (4504515, 45, 0, 2, 0, 1991, 0, 0)
     , (4504515, 46, 0, 2, 0, 1957, 0, 0)
     , (4504515, 47, 0, 2, 0, 2066, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504515, 4451, 2.3)
     , (4504515, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504515, 1, 'Elleriel, Searing Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504515, 0, 16, 135, 0.4, 640, 576, 640, 640, 576, 640, 640, 640, 640, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504515, 16, 16, 0, 0, 640, 576, 640, 640, 576, 640, 640, 640, 640, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504515, 17, 16, 135, 0.4, 640, 576, 640, 640, 576, 640, 640, 640, 640, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504515, 21, 16, 0, 0, 640, 576, 640, 640, 576, 640, 640, 640, 640, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
