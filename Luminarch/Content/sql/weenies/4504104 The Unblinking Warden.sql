-- Luminarch: boss of Panopticon from level 140. Looks and fights like the Blight Hollow Minion 36597. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4504104;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504104, 'lum4504104-theunblinkingwarden', 10, '2027-01-02 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504104, 1, 16)
     , (4504104, 2, 48)
     , (4504104, 3, 39)
     , (4504104, 6, -1)
     , (4504104, 7, -1)
     , (4504104, 16, 1)
     , (4504104, 25, 185)
     , (4504104, 27, 0)
     , (4504104, 68, 3)
     , (4504104, 72, 19)
     , (4504104, 93, 1032)
     , (4504104, 133, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504104, 1, True)
     , (4504104, 11, False)
     , (4504104, 12, True)
     , (4504104, 13, False)
     , (4504104, 14, True)
     , (4504104, 19, True)
     , (4504104, 29, False)
     , (4504104, 65, True)
     , (4504104, 66, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504104, 1, 5)
     , (4504104, 2, 0)
     , (4504104, 3, 3.7)
     , (4504104, 4, 8.5)
     , (4504104, 5, 1)
     , (4504104, 13, 0.76)
     , (4504104, 14, 0.76)
     , (4504104, 15, 0.68)
     , (4504104, 16, 0.84)
     , (4504104, 17, 0.64)
     , (4504104, 18, 0.76)
     , (4504104, 19, 0.64)
     , (4504104, 31, 12)
     , (4504104, 34, 1)
     , (4504104, 36, 1)
     , (4504104, 39, 1.2)
     , (4504104, 64, 0.5)
     , (4504104, 65, 0.5)
     , (4504104, 66, 0.33)
     , (4504104, 67, 0.25)
     , (4504104, 68, 0.67)
     , (4504104, 69, 0.5)
     , (4504104, 70, 0.25)
     , (4504104, 71, 1)
     , (4504104, 72, 1)
     , (4504104, 73, 1)
     , (4504104, 74, 1)
     , (4504104, 75, 1)
     , (4504104, 104, 10)
     , (4504104, 125, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504104, 1, 'The Unblinking Warden');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504104, 1, 33556792)
     , (4504104, 2, 150995101)
     , (4504104, 3, 536871013)
     , (4504104, 4, 805306413)
     , (4504104, 6, 67112967)
     , (4504104, 7, 268436617)
     , (4504104, 8, 100671140)
     , (4504104, 22, 872415367)
     , (4504104, 35, 1000);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504104, 1, 325, 0, 0)
     , (4504104, 2, 325, 0, 0)
     , (4504104, 3, 145, 0, 0)
     , (4504104, 4, 175, 0, 0)
     , (4504104, 5, 130, 0, 0)
     , (4504104, 6, 130, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504104, 1, 4638, 0, 0, 4800)
     , (4504104, 3, 600, 0, 0, 925)
     , (4504104, 5, 10, 0, 0, 140);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504104, 6, 0, 3, 0, 370, 0, 0)
     , (4504104, 7, 0, 3, 0, 450, 0, 0)
     , (4504104, 15, 0, 3, 0, 310, 0, 0)
     , (4504104, 20, 0, 3, 0, 150, 0, 0)
     , (4504104, 24, 0, 3, 0, 180, 0, 0)
     , (4504104, 45, 0, 3, 0, 360, 0, 0);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504104, 0, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 1, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0)
     , (4504104, 1, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 2, 0.44, 0.23, 0, 0.44, 0.23, 0, 0.44, 0.17, 0, 0.44, 0.17, 0)
     , (4504104, 2, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 3, 0, 0.23, 0.1, 0, 0.23, 0.2, 0, 0.17, 0.45, 0, 0.17, 0.45)
     , (4504104, 3, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 1, 0.23, 0.04, 0.2, 0.23, 0.04, 0.1, 0.23, 0.03, 0, 0.23, 0.03, 0)
     , (4504104, 4, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 2, 0, 0.3, 0.3, 0, 0.3, 0.4, 0, 0.3, 0.1, 0, 0.3, 0.1)
     , (4504104, 5, 4, 40, 0.75, 450, 342, 342, 306, 378, 288, 342, 288, 0, 2, 0, 0.2, 0.3, 0, 0.2, 0.2, 0, 0.2, 0, 0, 0.2, 0)
     , (4504104, 17, 4, 0, 0, 450, 342, 342, 306, 378, 288, 342, 288, 0, 3, 0, 0, 0.1, 0, 0, 0.1, 0, 0.13, 0.45, 0, 0.13, 0.45);
