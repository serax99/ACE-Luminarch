-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 9. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504519;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504519, 'lum4504519-ellerielastrallantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504519, 1, 440, 0, 0)
     , (4504519, 2, 500, 0, 0)
     , (4504519, 3, 500, 0, 0)
     , (4504519, 4, 440, 0, 0)
     , (4504519, 5, 490, 0, 0)
     , (4504519, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504519, 1, 36750, 0, 0, 37000)
     , (4504519, 3, 13000, 0, 0, 13500)
     , (4504519, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504519, 1, True)
     , (4504519, 6, True)
     , (4504519, 11, False)
     , (4504519, 12, True)
     , (4504519, 13, False)
     , (4504519, 14, True)
     , (4504519, 19, True)
     , (4504519, 50, True)
     , (4504519, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504519, 1, 33556955)
     , (4504519, 2, 150995087)
     , (4504519, 3, 536870985)
     , (4504519, 4, 805306368)
     , (4504519, 8, 100671332)
     , (4504519, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504519, 1, 5)
     , (4504519, 2, 0)
     , (4504519, 3, 0.9)
     , (4504519, 4, 5)
     , (4504519, 5, 1)
     , (4504519, 13, 0.9)
     , (4504519, 14, 1)
     , (4504519, 15, 1)
     , (4504519, 16, 0.9)
     , (4504519, 17, 10)
     , (4504519, 18, 1)
     , (4504519, 19, 1)
     , (4504519, 31, 12.5)
     , (4504519, 34, 1)
     , (4504519, 36, 1)
     , (4504519, 39, 1.43)
     , (4504519, 64, 0.8)
     , (4504519, 65, 0.8)
     , (4504519, 66, 0.6)
     , (4504519, 67, 0.5)
     , (4504519, 68, 0.8)
     , (4504519, 69, 0.5)
     , (4504519, 70, 0.5)
     , (4504519, 71, 1)
     , (4504519, 72, 1)
     , (4504519, 73, 1)
     , (4504519, 74, 1)
     , (4504519, 75, 1)
     , (4504519, 80, 3)
     , (4504519, 104, 10)
     , (4504519, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504519, 1, 16)
     , (4504519, 2, 20)
     , (4504519, 6, -1)
     , (4504519, 7, -1)
     , (4504519, 16, 1)
     , (4504519, 25, 795)
     , (4504519, 27, 0)
     , (4504519, 40, 2)
     , (4504519, 68, 9)
     , (4504519, 93, 1032)
     , (4504519, 133, 2)
     , (4504519, 307, 811);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504519, 6, 0, 2, 0, 4478, 0, 0)
     , (4504519, 7, 0, 2, 0, 3793, 0, 0)
     , (4504519, 13, 0, 2, 0, 4910, 0, 0)
     , (4504519, 15, 0, 2, 0, 2344, 0, 0)
     , (4504519, 20, 0, 2, 0, 300, 0, 0)
     , (4504519, 22, 0, 2, 0, 100, 0, 0)
     , (4504519, 24, 0, 2, 0, 300, 0, 0)
     , (4504519, 31, 0, 2, 0, 2285, 0, 0)
     , (4504519, 33, 0, 2, 0, 2285, 0, 0)
     , (4504519, 34, 0, 2, 0, 2285, 0, 0)
     , (4504519, 44, 0, 2, 0, 4910, 0, 0)
     , (4504519, 45, 0, 2, 0, 4910, 0, 0)
     , (4504519, 46, 0, 2, 0, 4890, 0, 0)
     , (4504519, 47, 0, 2, 0, 4983, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504519, 4451, 2.3)
     , (4504519, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504519, 1, 'Elleriel, Astral Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504519, 0, 16, 47, 0.4, 880, 792, 880, 880, 792, 880, 880, 880, 880, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504519, 16, 16, 0, 0, 880, 792, 880, 880, 792, 880, 880, 880, 880, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504519, 17, 16, 47, 0.4, 880, 792, 880, 880, 792, 880, 880, 880, 880, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504519, 21, 16, 0, 0, 880, 792, 880, 880, 792, 880, 880, 880, 880, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
