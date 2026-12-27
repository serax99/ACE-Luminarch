-- Luminarch: marketplace. A copy of the Tunlok Weapons Master (24596) of Candeth Keep, a little smaller than most Lugians (0.9, that one is 1.2) and with lines of its own
DELETE FROM `weenie` WHERE `class_Id` = 4500006;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500006, 'lum4500006-weaponsmaster', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500006, 1, 259, 0, 0)
     , (4500006, 2, 178, 0, 0)
     , (4500006, 3, 196, 0, 0)
     , (4500006, 4, 208, 0, 0)
     , (4500006, 5, 30, 0, 0)
     , (4500006, 6, 25, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500006, 1, 165, 0, 0, 254)
     , (4500006, 3, 170, 0, 0, 348)
     , (4500006, 5, 10, 0, 0, 35);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4500006, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0)
     , (4500006, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0.44, 0.17, 0, 0.44, 0.17, 0, 0.44, 0.17, 0, 0.44, 0.17, 0)
     , (4500006, 2, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0.17, 0, 0, 0.17, 0, 0, 0.17, 0, 0, 0.17, 0)
     , (4500006, 3, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0.23, 0.03, 0, 0.23, 0.03, 0, 0.23, 0.03, 0, 0.23, 0.03, 0)
     , (4500006, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0.3, 0, 0, 0.3, 0, 0, 0.3, 0, 0, 0.3, 0)
     , (4500006, 5, 4, 2, 0.75, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0.2, 0, 0, 0.2, 0, 0, 0.2, 0, 0, 0.2, 0)
     , (4500006, 6, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0.13, 0.18, 0, 0.13, 0.18, 0, 0.13, 0.18, 0, 0.13, 0.18)
     , (4500006, 7, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0.6, 0, 0, 0.6, 0, 0, 0.6, 0, 0, 0.6)
     , (4500006, 8, 4, 2, 0.75, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0.22, 0, 0, 0.22, 0, 0, 0.22, 0, 0, 0.22);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500006, 1, True)
     , (4500006, 12, True)
     , (4500006, 13, False)
     , (4500006, 19, False)
     , (4500006, 39, True)
     , (4500006, 41, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500006, 2, 23757, 0, 0, 0, False) /* Lugian Mace */
     , (4500006, 4, 75, -1, 0, 0, False) /* Helmet */
     , (4500006, 4, 8489, -1, 0, 0, False) /* Heaume */
     , (4500006, 4, 8488, -1, 0, 0, False) /* Armet */
     , (4500006, 4, 76, -1, 0, 0, False) /* Horned Helm */
     , (4500006, 4, 40, -1, 0, 0, False) /* Platemail Breastplate */
     , (4500006, 4, 57, -1, 0, 0, False) /* Platemail Gauntlets */
     , (4500006, 4, 61, -1, 0, 0, False) /* Platemail Girth */
     , (4500006, 4, 66, -1, 0, 0, False) /* Platemail Greaves */
     , (4500006, 4, 110, -1, 0, 0, False) /* Platemail Tassets */
     , (4500006, 4, 82, -1, 0, 0, False) /* Platemail Leggings */
     , (4500006, 4, 87, -1, 0, 0, False) /* Platemail Pauldrons */
     , (4500006, 4, 114, -1, 0, 0, False) /* Platemail Vambraces */
     , (4500006, 4, 107, -1, 0, 0, False) /* Sollerets */
     , (4500006, 4, 92, -1, 0, 0, False) /* Large Kite Shield */
     , (4500006, 4, 95, -1, 0, 0, False) /* Tower Shield */
     , (4500006, 4, 350, -1, 0, 0, False) /* Broad Sword */
     , (4500006, 4, 351, -1, 0, 0, False) /* Long Sword */
     , (4500006, 4, 353, -1, 0, 0, False) /* Tachi */
     , (4500006, 4, 331, -1, 0, 0, False) /* Mace */
     , (4500006, 4, 309, -1, 0, 0, False) /* Club */
     , (4500006, 4, 332, -1, 0, 0, False) /* Morning Star */
     , (4500006, 4, 359, -1, 0, 0, False) /* War Hammer */
     , (4500006, 4, 301, -1, 0, 0, False) /* Battle Axe */
     , (4500006, 4, 540, -1, 0, 0, False) /* Lugian Axe */
     , (4500006, 4, 543, -1, 0, 0, False) /* Lugian Mace */
     , (4500006, 4, 541, -1, 0, 0, False) /* Lugian Club */
     , (4500006, 4, 544, -1, 0, 0, False) /* Lugian Morning Star */
     , (4500006, 4, 306, -1, 0, 0, False) /* Longbow */
     , (4500006, 4, 311, -1, 0, 0, False) /* Heavy Crossbow */
     , (4500006, 4, 12463, -1, 0, 0, False) /* Atlatl */
     , (4500006, 4, 300, -1, 0, 0, False) /* Arrow */
     , (4500006, 4, 305, -1, 0, 0, False) /* Quarrel */
     , (4500006, 4, 12464, -1, 0, 0, False) /* Atlatl Dart */
     , (4500006, 4, 4586, -1, 0, 0, False) /* Bundle of Arrowheads */
     , (4500006, 4, 4585, -1, 0, 0, False) /* Bundle of Arrowshafts */
     , (4500006, 4, 5339, -1, 0, 0, False) /* Bundle of Quarrelshafts */
     , (4500006, 4, 15296, -1, 0, 0, False) /* Bundle of Atlatl Dart Shafts */
     , (4500006, 4, 23857, -1, 0, 0, False) /* Bundle of Spiketails */
     , (4500006, 4, 3599, -1, 0, 0, False) /* Blunt Arrow */
     , (4500006, 4, 3603, -1, 0, 0, False) /* Blunt Quarrel */
     , (4500006, 4, 3601, -1, 0, 0, False) /* Frog Crotch Arrow */
     , (4500006, 4, 3605, -1, 0, 0, False) /* Frog Crotch Quarrel */
     , (4500006, 4, 3598, -1, 0, 0, False) /* Armor Piercing Arrow */
     , (4500006, 4, 3602, -1, 0, 0, False) /* Armor Piercing Quarrel */
     , (4500006, 4, 9359, -1, 0, 0, False) /* Wrapped Bundle of Arrowheads */
     , (4500006, 4, 9363, -1, 0, 0, False) /* Wrapped Bundle of Broad Arrowheads */
     , (4500006, 4, 9362, -1, 0, 0, False) /* Wrapped Bundle of Blunt Arrowheads */
     , (4500006, 4, 9361, -1, 0, 0, False) /* Wrapped Bundle of Armor Piercing Arrowheads */
     , (4500006, 4, 9366, -1, 0, 0, False) /* Wrapped Bundle of Frog Crotch Arrowheads */
     , (4500006, 4, 9377, -1, 0, 0, False) /* Wrapped Bundle of Arrowshafts */
     , (4500006, 4, 9378, -1, 0, 0, False) /* Wrapped Bundle of Quarrelshafts */
     , (4500006, 4, 23858, -1, 0, 0, False) /* Bundle of Wrapped Spiketails */
     , (4500006, 4, 15298, -1, 0, 0, False) /* Wrapped Bundle of Atlatl Dartshafts */
     , (4500006, 4, 2621, -1, 0, 0, False) /* Trade Note (100) */
     , (4500006, 4, 2622, -1, 0, 0, False) /* Trade Note (500) */
     , (4500006, 4, 2623, -1, 0, 0, False) /* Trade Note (1,000) */
     , (4500006, 4, 2624, -1, 0, 0, False) /* Trade Note (5,000) */
     , (4500006, 4, 2625, -1, 0, 0, False) /* Trade Note (10,000) */
     , (4500006, 4, 2626, -1, 0, 0, False) /* Trade Note (50,000) */
     , (4500006, 4, 2627, -1, 0, 0, False) /* Trade Note (100,000) */
     , (4500006, 4, 20628, -1, 0, 0, False) /* Trade Note (150,000) */
     , (4500006, 4, 20629, -1, 0, 0, False) /* Trade Note (200,000) */
     , (4500006, 4, 20630, -1, 0, 0, False) /* Trade Note (250,000) */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500006, 1, 33557003)
     , (4500006, 2, 150994950)
     , (4500006, 3, 536870922)
     , (4500006, 4, 805306371)
     , (4500006, 6, 67113158)
     , (4500006, 7, 268436174)
     , (4500006, 8, 100667447);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500006, 1, 5)
     , (4500006, 2, 0)
     , (4500006, 3, 0.16)
     , (4500006, 4, 5)
     , (4500006, 5, 1)
     , (4500006, 11, 300)
     , (4500006, 12, 0.5)
     , (4500006, 13, 0.9)
     , (4500006, 14, 1)
     , (4500006, 15, 1.1)
     , (4500006, 16, 0.4)
     , (4500006, 17, 0.4)
     , (4500006, 18, 1)
     , (4500006, 19, 0.6)
     , (4500006, 37, 1)
     , (4500006, 38, 1.4)
     , (4500006, 54, 3)
     , (4500006, 64, 1)
     , (4500006, 65, 1)
     , (4500006, 66, 1)
     , (4500006, 67, 1)
     , (4500006, 68, 1)
     , (4500006, 69, 1)
     , (4500006, 70, 1)
     , (4500006, 71, 1)
     , (4500006, 72, 1)
     , (4500006, 73, 1)
     , (4500006, 74, 1)
     , (4500006, 75, 1)
     , (4500006, 104, 10)
     , (4500006, 125, 1)
     , (4500006, 39, 0.9) /* DefaultScale */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500006, 1, 16)
     , (4500006, 2, 5)
     , (4500006, 3, 21)
     , (4500006, 6, -1)
     , (4500006, 7, -1)
     , (4500006, 8, 120)
     , (4500006, 16, 32)
     , (4500006, 25, 126)
     , (4500006, 27, 0)
     , (4500006, 74, 1074004231)
     , (4500006, 75, 0)
     , (4500006, 76, 1000000)
     , (4500006, 93, 2098200)
     , (4500006, 126, 50000)
     , (4500006, 127, 45000)
     , (4500006, 133, 4)
     , (4500006, 134, 16)
     , (4500006, 146, 2954);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500006, 1, 'Grevok the Weapons Master')
     , (4500006, 5, 'Weapons Master')
     , (4500006, 24, 'Candeth Keep');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 1, NULL, NULL, NULL, NULL, 1, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Welcome to the marketplace. Look over my weapons. Each one is as sturdy as the stone of Linvak.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.25, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Walk with strength.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.5, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Strike hard, and strike first.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.75, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Keep your blade dry and your grip firm.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 1, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Come back when that edge grows dull. They all do.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.25, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'It will serve someone.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.5, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'A fair trade. My thanks.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.75, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'I have seen worse. I have also seen better.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 1, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'You carried that all the way here? Hah! You are stronger than you look.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.25, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'May it stand between you and harm.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.5, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Agreed. The stone has heard our bargain.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 0.75, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Good choice. Try not to test it on the other merchants.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500006, 2, 1, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Feel the weight of it. That is Lugian pride in your hand.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);
