-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 1. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504511;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504511, 'lum4504511-ellerielglimmeringlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504511, 1, 400, 0, 0)
     , (4504511, 2, 500, 0, 0)
     , (4504511, 3, 500, 0, 0)
     , (4504511, 4, 350, 0, 0)
     , (4504511, 5, 490, 0, 0)
     , (4504511, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504511, 1, 2850, 0, 0, 3100)
     , (4504511, 3, 5000, 0, 0, 5500)
     , (4504511, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504511, 1, True)
     , (4504511, 6, True)
     , (4504511, 11, False)
     , (4504511, 12, True)
     , (4504511, 13, False)
     , (4504511, 14, True)
     , (4504511, 19, True)
     , (4504511, 50, True)
     , (4504511, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504511, 1, 33556955)
     , (4504511, 2, 150995087)
     , (4504511, 3, 536870985)
     , (4504511, 4, 805306368)
     , (4504511, 8, 100671332)
     , (4504511, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504511, 1, 5)
     , (4504511, 2, 0)
     , (4504511, 3, 0.9)
     , (4504511, 4, 5)
     , (4504511, 5, 1)
     , (4504511, 13, 0.9)
     , (4504511, 14, 1)
     , (4504511, 15, 1)
     , (4504511, 16, 0.9)
     , (4504511, 17, 10)
     , (4504511, 18, 1)
     , (4504511, 19, 1)
     , (4504511, 31, 12.5)
     , (4504511, 34, 1)
     , (4504511, 36, 1)
     , (4504511, 39, 1.43)
     , (4504511, 64, 0.8)
     , (4504511, 65, 0.8)
     , (4504511, 66, 0.6)
     , (4504511, 67, 0.5)
     , (4504511, 68, 0.8)
     , (4504511, 69, 0.5)
     , (4504511, 70, 0.5)
     , (4504511, 71, 1)
     , (4504511, 72, 1)
     , (4504511, 73, 1)
     , (4504511, 74, 1)
     , (4504511, 75, 1)
     , (4504511, 80, 3)
     , (4504511, 104, 10)
     , (4504511, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504511, 1, 16)
     , (4504511, 2, 20)
     , (4504511, 6, -1)
     , (4504511, 7, -1)
     , (4504511, 16, 1)
     , (4504511, 25, 320)
     , (4504511, 27, 0)
     , (4504511, 40, 2)
     , (4504511, 68, 9)
     , (4504511, 93, 1032)
     , (4504511, 133, 2)
     , (4504511, 307, 56);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504511, 6, 0, 2, 0, 682, 0, 0)
     , (4504511, 7, 0, 2, 0, 753, 0, 0)
     , (4504511, 13, 0, 2, 0, 705, 0, 0)
     , (4504511, 15, 0, 2, 0, 434, 0, 0)
     , (4504511, 20, 0, 2, 0, 300, 0, 0)
     , (4504511, 22, 0, 2, 0, 100, 0, 0)
     , (4504511, 24, 0, 2, 0, 300, 0, 0)
     , (4504511, 31, 0, 2, 0, 236, 0, 0)
     , (4504511, 33, 0, 2, 0, 236, 0, 0)
     , (4504511, 34, 0, 2, 0, 236, 0, 0)
     , (4504511, 44, 0, 2, 0, 705, 0, 0)
     , (4504511, 45, 0, 2, 0, 705, 0, 0)
     , (4504511, 46, 0, 2, 0, 671, 0, 0)
     , (4504511, 47, 0, 2, 0, 780, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504511, 4451, 2.3)
     , (4504511, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504511, 1, 'Elleriel, Glimmering Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504511, 0, 16, 276, 0.4, 400, 360, 400, 400, 360, 400, 400, 400, 400, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504511, 16, 16, 0, 0, 400, 360, 400, 400, 360, 400, 400, 400, 400, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504511, 17, 16, 276, 0.4, 400, 360, 400, 400, 360, 400, 400, 400, 400, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504511, 21, 16, 0, 0, 400, 360, 400, 400, 360, 400, 400, 400, 400, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
