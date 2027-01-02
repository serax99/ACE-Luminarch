-- Luminarch: dungeon of the week, boss of Underground Forest. Creatures of tier 2. Looks and moves like weenie 35059. The numbers are explained in Luminarch/CREATURES.md
DELETE FROM `weenie` WHERE `class_Id` = 4504512;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504512, 'lum4504512-ellerielkindledlantern', 10, '2026-12-28 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504512, 1, 400, 0, 0)
     , (4504512, 2, 500, 0, 0)
     , (4504512, 3, 500, 0, 0)
     , (4504512, 4, 350, 0, 0)
     , (4504512, 5, 490, 0, 0)
     , (4504512, 6, 490, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504512, 1, 6750, 0, 0, 7000)
     , (4504512, 3, 6000, 0, 0, 6500)
     , (4504512, 5, 50000, 0, 0, 50490);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504512, 1, True)
     , (4504512, 6, True)
     , (4504512, 11, False)
     , (4504512, 12, True)
     , (4504512, 13, False)
     , (4504512, 14, True)
     , (4504512, 19, True)
     , (4504512, 50, True)
     , (4504512, 120, True);

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504512, 1, 33556955)
     , (4504512, 2, 150995087)
     , (4504512, 3, 536870985)
     , (4504512, 4, 805306368)
     , (4504512, 8, 100671332)
     , (4504512, 35, 2000);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504512, 1, 5)
     , (4504512, 2, 0)
     , (4504512, 3, 0.9)
     , (4504512, 4, 5)
     , (4504512, 5, 1)
     , (4504512, 13, 0.9)
     , (4504512, 14, 1)
     , (4504512, 15, 1)
     , (4504512, 16, 0.9)
     , (4504512, 17, 10)
     , (4504512, 18, 1)
     , (4504512, 19, 1)
     , (4504512, 31, 12.5)
     , (4504512, 34, 1)
     , (4504512, 36, 1)
     , (4504512, 39, 1.43)
     , (4504512, 64, 0.8)
     , (4504512, 65, 0.8)
     , (4504512, 66, 0.6)
     , (4504512, 67, 0.5)
     , (4504512, 68, 0.8)
     , (4504512, 69, 0.5)
     , (4504512, 70, 0.5)
     , (4504512, 71, 1)
     , (4504512, 72, 1)
     , (4504512, 73, 1)
     , (4504512, 74, 1)
     , (4504512, 75, 1)
     , (4504512, 80, 3)
     , (4504512, 104, 10)
     , (4504512, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504512, 1, 16)
     , (4504512, 2, 20)
     , (4504512, 6, -1)
     , (4504512, 7, -1)
     , (4504512, 16, 1)
     , (4504512, 25, 345)
     , (4504512, 27, 0)
     , (4504512, 40, 2)
     , (4504512, 68, 9)
     , (4504512, 93, 1032)
     , (4504512, 133, 2)
     , (4504512, 307, 78);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504512, 6, 0, 2, 0, 863, 0, 0)
     , (4504512, 7, 0, 2, 0, 896, 0, 0)
     , (4504512, 13, 0, 2, 0, 905, 0, 0)
     , (4504512, 15, 0, 2, 0, 523, 0, 0)
     , (4504512, 20, 0, 2, 0, 300, 0, 0)
     , (4504512, 22, 0, 2, 0, 100, 0, 0)
     , (4504512, 24, 0, 2, 0, 300, 0, 0)
     , (4504512, 31, 0, 2, 0, 330, 0, 0)
     , (4504512, 33, 0, 2, 0, 330, 0, 0)
     , (4504512, 34, 0, 2, 0, 330, 0, 0)
     , (4504512, 44, 0, 2, 0, 905, 0, 0)
     , (4504512, 45, 0, 2, 0, 905, 0, 0)
     , (4504512, 46, 0, 2, 0, 872, 0, 0)
     , (4504512, 47, 0, 2, 0, 980, 0, 0);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4504512, 4451, 2.3)
     , (4504512, 4439, 2.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504512, 1, 'Elleriel, Kindled Lantern');

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504512, 0, 16, 242, 0.4, 460, 414, 460, 460, 414, 460, 460, 460, 460, 1, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504512, 16, 16, 0, 0, 460, 414, 460, 460, 414, 460, 460, 460, 460, 2, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4, 0.4)
     , (4504512, 17, 16, 242, 0.4, 460, 414, 460, 460, 414, 460, 460, 460, 460, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2)
     , (4504512, 21, 16, 0, 0, 460, 414, 460, 460, 414, 460, 460, 460, 460, 2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2, 0.2);
