-- Luminarch: boss of Nevius Passage for levels below 35. Looks and fights like the Master of the Pack 12018. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4504401;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504401, 'lum4504401-oldnotchfin', 10, '2027-01-02 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504401, 1, 16)
     , (4504401, 2, 16)
     , (4504401, 3, 14)
     , (4504401, 6, -1)
     , (4504401, 7, -1)
     , (4504401, 16, 1)
     , (4504401, 25, 25)
     , (4504401, 40, 2)
     , (4504401, 68, 13)
     , (4504401, 93, 1032)
     , (4504401, 133, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504401, 1, True)
     , (4504401, 11, False)
     , (4504401, 12, True)
     , (4504401, 13, False)
     , (4504401, 14, True)
     , (4504401, 19, True)
     , (4504401, 29, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504401, 1, 5)
     , (4504401, 2, 0)
     , (4504401, 3, 6.067)
     , (4504401, 4, 5)
     , (4504401, 5, 2)
     , (4504401, 12, 0.5)
     , (4504401, 13, 0.42)
     , (4504401, 14, 0.49)
     , (4504401, 15, 0.7)
     , (4504401, 16, 0.37)
     , (4504401, 17, 0.7)
     , (4504401, 18, 0.6)
     , (4504401, 19, 0.49)
     , (4504401, 31, 24)
     , (4504401, 34, 1)
     , (4504401, 36, 1)
     , (4504401, 39, 1.68)
     , (4504401, 41, 600)
     , (4504401, 43, 5)
     , (4504401, 64, 0.6)
     , (4504401, 65, 0.75)
     , (4504401, 66, 1)
     , (4504401, 67, 1)
     , (4504401, 68, 0.66)
     , (4504401, 69, 1)
     , (4504401, 70, 0.75)
     , (4504401, 71, 1)
     , (4504401, 72, 1)
     , (4504401, 73, 1)
     , (4504401, 74, 1)
     , (4504401, 75, 1)
     , (4504401, 104, 10)
     , (4504401, 125, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504401, 1, 'Old Notchfin')
     , (4504401, 45, 'KilltaskRareGame_0609');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504401, 1, 33554489)
     , (4504401, 2, 150994970)
     , (4504401, 3, 536870928)
     , (4504401, 4, 805306378)
     , (4504401, 6, 67109313)
     , (4504401, 7, 268435556)
     , (4504401, 8, 100667939)
     , (4504401, 22, 872415268)
     , (4504401, 35, 453);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504401, 1, 105, 0, 0)
     , (4504401, 2, 120, 0, 0)
     , (4504401, 3, 120, 0, 0)
     , (4504401, 4, 105, 0, 0)
     , (4504401, 5, 75, 0, 0)
     , (4504401, 6, 70, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504401, 1, 490, 0, 0, 550)
     , (4504401, 3, 200, 0, 0, 320)
     , (4504401, 5, 0, 0, 0, 70);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504401, 6, 0, 3, 0, 26, 0, 0)
     , (4504401, 7, 0, 3, 0, 92, 0, 0)
     , (4504401, 15, 0, 3, 0, 54, 0, 0)
     , (4504401, 20, 0, 2, 0, 50, 0, 0)
     , (4504401, 22, 0, 2, 0, 60, 0, 0)
     , (4504401, 24, 0, 2, 0, 60, 0, 0)
     , (4504401, 45, 0, 3, 0, 95, 0, 0);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504401, 0, 2, 22, 0.75, 80, 34, 39, 56, 30, 56, 48, 39, 0, 2, 0.4, 0.1, 0, 0.4, 0.1, 0, 0, 0, 0, 0, 0, 0)
     , (4504401, 10, 2, 16, 0.5, 60, 25, 29, 42, 22, 42, 36, 29, 0, 3, 0, 0.2, 0.8, 0, 0.2, 0.8, 0, 0, 0, 0, 0, 0)
     , (4504401, 13, 2, 16, 0.5, 60, 25, 29, 42, 22, 42, 36, 29, 0, 3, 0, 0, 0, 0, 0, 0, 0.1, 0.3, 0.7, 0.1, 0.3, 0.7)
     , (4504401, 16, 4, 0, 0, 80, 34, 39, 56, 30, 56, 48, 39, 0, 2, 0.6, 0.7, 0.2, 0.6, 0.7, 0.2, 0.9, 0.7, 0.3, 0.9, 0.7, 0.3);
