-- Luminarch: boss of Nevius Passage from level 35. Looks and fights like the Jungle Reaver 22745. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4504402;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504402, 'lum4504402-oldnotchfin', 10, '2027-01-02 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504402, 1, 16)
     , (4504402, 2, 16)
     , (4504402, 3, 2)
     , (4504402, 6, -1)
     , (4504402, 7, -1)
     , (4504402, 16, 1)
     , (4504402, 25, 50)
     , (4504402, 40, 2)
     , (4504402, 68, 13)
     , (4504402, 93, 1032)
     , (4504402, 133, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504402, 1, True)
     , (4504402, 11, False)
     , (4504402, 12, True)
     , (4504402, 13, False)
     , (4504402, 14, True)
     , (4504402, 19, True)
     , (4504402, 29, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504402, 1, 5)
     , (4504402, 2, 0)
     , (4504402, 3, 0.067)
     , (4504402, 4, 5)
     , (4504402, 5, 2)
     , (4504402, 12, 0.5)
     , (4504402, 13, 0.47)
     , (4504402, 14, 0.49)
     , (4504402, 15, 0.7)
     , (4504402, 16, 0.37)
     , (4504402, 17, 0.7)
     , (4504402, 18, 0.6)
     , (4504402, 19, 0.49)
     , (4504402, 31, 24)
     , (4504402, 34, 1)
     , (4504402, 36, 1)
     , (4504402, 39, 2.4)
     , (4504402, 64, 1)
     , (4504402, 65, 0.75)
     , (4504402, 66, 0.6)
     , (4504402, 67, 0.38)
     , (4504402, 68, 1)
     , (4504402, 69, 0.75)
     , (4504402, 70, 0.75)
     , (4504402, 71, 1)
     , (4504402, 72, 1)
     , (4504402, 73, 1)
     , (4504402, 74, 1)
     , (4504402, 75, 1)
     , (4504402, 104, 10)
     , (4504402, 125, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504402, 1, 'Old Notchfin');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504402, 1, 33554489)
     , (4504402, 2, 150994970)
     , (4504402, 3, 536870928)
     , (4504402, 4, 805306378)
     , (4504402, 6, 67109313)
     , (4504402, 7, 268435556)
     , (4504402, 8, 100667939)
     , (4504402, 22, 872415268)
     , (4504402, 35, 451);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504402, 1, 105, 0, 0)
     , (4504402, 2, 140, 0, 0)
     , (4504402, 3, 120, 0, 0)
     , (4504402, 4, 105, 0, 0)
     , (4504402, 5, 80, 0, 0)
     , (4504402, 6, 65, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504402, 1, 1430, 0, 0, 1500)
     , (4504402, 3, 200, 0, 0, 340)
     , (4504402, 5, 0, 0, 0, 65);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504402, 6, 0, 3, 0, 100, 0, 0)
     , (4504402, 7, 0, 3, 0, 175, 0, 0)
     , (4504402, 15, 0, 3, 0, 120, 0, 0)
     , (4504402, 20, 0, 2, 0, 80, 0, 0)
     , (4504402, 22, 0, 2, 0, 60, 0, 0)
     , (4504402, 24, 0, 2, 0, 45, 0, 0)
     , (4504402, 45, 0, 3, 0, 140, 0, 0);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504402, 0, 2, 25, 0.75, 60, 28, 29, 42, 22, 42, 36, 29, 0, 2, 0.4, 0.1, 0, 0.4, 0.1, 0, 0, 0, 0, 0, 0, 0)
     , (4504402, 10, 2, 18, 0.5, 40, 19, 20, 28, 15, 28, 24, 20, 0, 3, 0, 0.2, 0.8, 0, 0.2, 0.8, 0, 0, 0, 0, 0, 0)
     , (4504402, 13, 2, 18, 0.5, 40, 19, 20, 28, 15, 28, 24, 20, 0, 3, 0, 0, 0, 0, 0, 0, 0.1, 0.3, 0.7, 0.1, 0.3, 0.7)
     , (4504402, 16, 4, 0, 0, 60, 28, 29, 42, 22, 42, 36, 29, 0, 2, 0.6, 0.7, 0.2, 0.6, 0.7, 0.2, 0.9, 0.7, 0.3, 0.9, 0.7, 0.3);
