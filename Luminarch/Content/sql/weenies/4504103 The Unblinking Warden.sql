-- Luminarch: boss of Panopticon for levels below 140. Looks and fights like the Telumiat Hollow Minion 23555. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4504103;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4504103, 'lum4504103-theunblinkingwarden', 10, '2027-01-02 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4504103, 1, 16)
     , (4504103, 2, 48)
     , (4504103, 3, 14)
     , (4504103, 6, -1)
     , (4504103, 7, -1)
     , (4504103, 16, 1)
     , (4504103, 25, 115)
     , (4504103, 27, 0)
     , (4504103, 68, 3)
     , (4504103, 72, 19)
     , (4504103, 93, 1032)
     , (4504103, 133, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4504103, 1, True)
     , (4504103, 11, False)
     , (4504103, 12, True)
     , (4504103, 13, False)
     , (4504103, 14, True)
     , (4504103, 19, True)
     , (4504103, 29, False)
     , (4504103, 65, True)
     , (4504103, 66, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4504103, 1, 5)
     , (4504103, 2, 0)
     , (4504103, 3, 3.5)
     , (4504103, 4, 8.5)
     , (4504103, 5, 1)
     , (4504103, 12, 0.5)
     , (4504103, 13, 0.76)
     , (4504103, 14, 0.76)
     , (4504103, 15, 0.68)
     , (4504103, 16, 0.84)
     , (4504103, 17, 0.64)
     , (4504103, 18, 0.76)
     , (4504103, 19, 0.64)
     , (4504103, 31, 12)
     , (4504103, 34, 1)
     , (4504103, 36, 1)
     , (4504103, 39, 1.2)
     , (4504103, 64, 0.5)
     , (4504103, 65, 0.5)
     , (4504103, 66, 0.33)
     , (4504103, 67, 0.25)
     , (4504103, 68, 0.67)
     , (4504103, 69, 0.5)
     , (4504103, 70, 0.25)
     , (4504103, 71, 1)
     , (4504103, 72, 1)
     , (4504103, 73, 1)
     , (4504103, 74, 1)
     , (4504103, 75, 1)
     , (4504103, 104, 10)
     , (4504103, 125, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4504103, 1, 'The Unblinking Warden');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4504103, 1, 33556792)
     , (4504103, 2, 150995101)
     , (4504103, 3, 536871013)
     , (4504103, 4, 805306413)
     , (4504103, 6, 67112967)
     , (4504103, 7, 268436617)
     , (4504103, 8, 100671140)
     , (4504103, 22, 872415367)
     , (4504103, 35, 455);

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4504103, 1, 300, 0, 0)
     , (4504103, 2, 300, 0, 0)
     , (4504103, 3, 200, 0, 0)
     , (4504103, 4, 250, 0, 0)
     , (4504103, 5, 250, 0, 0)
     , (4504103, 6, 50, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4504103, 1, 4350, 0, 0, 4500)
     , (4504103, 3, 250, 0, 0, 550)
     , (4504103, 5, 0, 0, 0, 50);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4504103, 6, 0, 3, 0, 345, 0, 0)
     , (4504103, 7, 0, 3, 0, 450, 0, 0)
     , (4504103, 15, 0, 3, 0, 310, 0, 0)
     , (4504103, 20, 0, 3, 0, 150, 0, 0)
     , (4504103, 24, 0, 3, 0, 180, 0, 0)
     , (4504103, 45, 0, 3, 0, 305, 0, 0);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4504103, 0, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 1, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0)
     , (4504103, 1, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 2, 0.44, 0.23, 0, 0.44, 0.23, 0, 0.44, 0.17, 0, 0.44, 0.17, 0)
     , (4504103, 2, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 3, 0, 0.23, 0.1, 0, 0.23, 0.2, 0, 0.17, 0.45, 0, 0.17, 0.45)
     , (4504103, 3, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 1, 0.23, 0.04, 0.2, 0.23, 0.04, 0.1, 0.23, 0.03, 0, 0.23, 0.03, 0)
     , (4504103, 4, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 2, 0, 0.3, 0.3, 0, 0.3, 0.4, 0, 0.3, 0.1, 0, 0.3, 0.1)
     , (4504103, 5, 4, 20, 0.75, 290, 220, 220, 197, 244, 186, 220, 186, 0, 2, 0, 0.2, 0.3, 0, 0.2, 0.2, 0, 0.2, 0, 0, 0.2, 0)
     , (4504103, 17, 4, 0, 0, 290, 220, 220, 197, 244, 186, 220, 186, 0, 3, 0, 0, 0.1, 0, 0, 0.1, 0, 0.13, 0.45, 0, 0.13, 0.45);
