-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 6. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504516;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504516, 'lum4504516-ellerielincandescentlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504516, 1, 400, 0, 0)
     , (4504516, 2, 500, 0, 0)
     , (4504516, 3, 500, 0, 0)
     , (4504516, 4, 350, 0, 0)
     , (4504516, 5, 490, 0, 0)
     , (4504516, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504516, 1, 11750, 0, 0, 12000)
     , (4504516, 3, 10000, 0, 0, 10500)
     , (4504516, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504516, 1, True)
     , (4504516, 6, True)
     , (4504516, 11, False)
     , (4504516, 12, True)
     , (4504516, 13, False)
     , (4504516, 14, True)
     , (4504516, 19, True)
     , (4504516, 50, True)
     , (4504516, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504516, 1, 33556955)
     , (4504516, 2, 150995087)
     , (4504516, 3, 536870985)
     , (4504516, 4, 805306368)
     , (4504516, 8, 100671332)
     , (4504516, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504516, 1, 5)
     , (4504516, 2, 0)
     , (4504516, 3, 0.9)
     , (4504516, 4, 5)
     , (4504516, 5, 1)
     , (4504516, 13, 0.9)
     , (4504516, 14, 1)
     , (4504516, 15, 1)
     , (4504516, 16, 0.9)
     , (4504516, 17, 10)
     , (4504516, 18, 1)
     , (4504516, 19, 1)
     , (4504516, 31, 12.5)
     , (4504516, 34, 1)
     , (4504516, 36, 1)
     , (4504516, 39, 1.43)
     , (4504516, 64, 0.8)
     , (4504516, 65, 0.8)
     , (4504516, 66, 0.6)
     , (4504516, 67, 0.5)
     , (4504516, 68, 0.8)
     , (4504516, 69, 0.5)
     , (4504516, 70, 0.5)
     , (4504516, 71, 1)
     , (4504516, 72, 1)
     , (4504516, 73, 1)
     , (4504516, 74, 1)
     , (4504516, 75, 1)
     , (4504516, 80, 3)
     , (4504516, 104, 10)
     , (4504516, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504516, 1, 16)
     , (4504516, 2, 20)
     , (4504516, 6, -1)
     , (4504516, 7, -1)
     , (4504516, 16, 1)
     , (4504516, 25, 570)
     , (4504516, 27, 0)
     , (4504516, 40, 2)
     , (4504516, 68, 9)
     , (4504516, 93, 1032)
     , (4504516, 133, 2)
     , (4504516, 307, 325);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504516, 6, 0, 2, 0, 2386, 0, 0)
     , (4504516, 7, 0, 2, 0, 2119, 0, 0)
     , (4504516, 13, 0, 2, 0, 2596, 0, 0)
     , (4504516, 15, 0, 2, 0, 1287, 0, 0)
     , (4504516, 20, 0, 2, 0, 300, 0, 0)
     , (4504516, 22, 0, 2, 0, 100, 0, 0)
     , (4504516, 24, 0, 2, 0, 300, 0, 0)
     , (4504516, 31, 0, 2, 0, 1152, 0, 0)
     , (4504516, 33, 0, 2, 0, 1152, 0, 0)
     , (4504516, 34, 0, 2, 0, 1152, 0, 0)
     , (4504516, 44, 0, 2, 0, 2596, 0, 0)
     , (4504516, 45, 0, 2, 0, 2596, 0, 0)
     , (4504516, 46, 0, 2, 0, 2563, 0, 0)
     , (4504516, 47, 0, 2, 0, 2671, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504516, 4451, 2.3)
     , (4504516, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504516, 1, 'Elleriel, Incandescent Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504516, 0, 16, 101, 0.4, 700, 630, 700, 700, 630, 700, 700, 700, 700, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504516, 16, 16, 0, 0, 700, 630, 700, 700, 630, 700, 700, 700, 700, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504516, 17, 16, 101, 0.4, 700, 630, 700, 700, 630, 700, 700, 700, 700, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504516, 21, 16, 0, 0, 700, 630, 700, 700, 630, 700, 700, 700, 700, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
