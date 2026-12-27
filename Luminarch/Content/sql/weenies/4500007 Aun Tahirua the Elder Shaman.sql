-- Luminarch: marketplace. A copy of Aun Amanaualuan the Elder Shaman (24594) of Candeth Keep, who also sells Mana Scarabs, a little smaller (1.25, that one is 1.4) and with lines of its own
DELETE FROM `weenie` WHERE `class_Id` = 4500007;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500007, 'lum4500007-eldershaman', 12, '2026-12-27 00:00:00') /* Vendor */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500007, 1, 130, 0, 0)
     , (4500007, 2, 113, 0, 0)
     , (4500007, 3, 92, 0, 0)
     , (4500007, 4, 125, 0, 0)
     , (4500007, 5, 245, 0, 0)
     , (4500007, 6, 261, 0, 0);

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500007, 1, 100, 0, 0, 157)
     , (4500007, 3, 100, 0, 0, 213)
     , (4500007, 5, 200, 0, 0, 461);

INSERT INTO `weenie_properties_body_part` (`object_Id`, `key`, `d_Type`, `d_Val`, `d_Var`, `base_Armor`, `armor_Vs_Slash`, `armor_Vs_Pierce`, `armor_Vs_Bludgeon`, `armor_Vs_Cold`, `armor_Vs_Fire`, `armor_Vs_Acid`, `armor_Vs_Electric`, `armor_Vs_Nether`, `b_h`, `h_l_f`, `m_l_f`, `l_l_f`, `h_r_f`, `m_r_f`, `l_r_f`, `h_l_b`, `m_l_b`, `l_l_b`, `h_r_b`, `m_r_b`, `l_r_b`)
VALUES (4500007, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0, 0.33, 0, 0)
     , (4500007, 1, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0.44, 0.17, 0, 0.44, 0.17, 0, 0.44, 0.17, 0, 0.44, 0.17, 0)
     , (4500007, 2, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0.17, 0, 0, 0.17, 0, 0, 0.17, 0, 0, 0.17, 0)
     , (4500007, 3, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0.23, 0.03, 0, 0.23, 0.03, 0, 0.23, 0.03, 0, 0.23, 0.03, 0)
     , (4500007, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0.3, 0, 0, 0.3, 0, 0, 0.3, 0, 0, 0.3, 0)
     , (4500007, 5, 4, 2, 0.75, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0.2, 0, 0, 0.2, 0, 0, 0.2, 0, 0, 0.2, 0)
     , (4500007, 6, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0.13, 0.18, 0, 0.13, 0.18, 0, 0.13, 0.18, 0, 0.13, 0.18)
     , (4500007, 7, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0.6, 0, 0, 0.6, 0, 0, 0.6, 0, 0, 0.6)
     , (4500007, 8, 4, 2, 0.75, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0.22, 0, 0, 0.22, 0, 0, 0.22, 0, 0, 0.22);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500007, 1, True)
     , (4500007, 6, False)
     , (4500007, 12, True)
     , (4500007, 13, False)
     , (4500007, 19, False)
     , (4500007, 39, True)
     , (4500007, 41, True)
     , (4500007, 50, True)
     , (4500007, 51, True)
     , (4500007, 52, True);

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500007, 4, 5940, -1, 0, 0, False) /* Smelting Pot */
     , (4500007, 4, 41424, -1, 0, 0, False) /* Refining Polish (Mana) */
     , (4500007, 4, 41425, -1, 0, 0, False) /* Refining Polish (Stamina) */
     , (4500007, 4, 691, -1, 0, 0, False) /* Lead Scarab */
     , (4500007, 4, 689, -1, 0, 0, False) /* Iron Scarab */
     , (4500007, 4, 686, -1, 0, 0, False) /* Copper Scarab */
     , (4500007, 4, 688, -1, 0, 0, False) /* Silver Scarab */
     , (4500007, 4, 687, -1, 0, 0, False) /* Gold Scarab */
     , (4500007, 4, 690, -1, 0, 0, False) /* Pyreal Scarab */
     , (4500007, 4, 8897, -1, 0, 0, False) /* Platinum Scarab */
     , (4500007, 4, 37155, -1, 0, 0, False) /* Mana Scarab */
     , (4500007, 4, 20631, -1, 0, 0, False) /* Prismatic Taper */
     , (4500007, 4, 774, -1, 0, 0, False) /* Hyssop */
     , (4500007, 4, 775, -1, 0, 0, False) /* Mandrake */
     , (4500007, 4, 778, -1, 0, 0, False) /* Saffron */
     , (4500007, 4, 768, -1, 0, 0, False) /* Damiana */
     , (4500007, 4, 776, -1, 0, 0, False) /* Mugwort */
     , (4500007, 4, 766, -1, 0, 0, False) /* Bistort */
     , (4500007, 4, 780, -1, 0, 0, False) /* Wormwood */
     , (4500007, 4, 765, -1, 0, 0, False) /* Amaranth */
     , (4500007, 4, 625, -1, 0, 0, False) /* Ginseng */
     , (4500007, 4, 772, -1, 0, 0, False) /* Hawthorn */
     , (4500007, 4, 770, -1, 0, 0, False) /* Eyebright */
     , (4500007, 4, 771, -1, 0, 0, False) /* Frankincense */
     , (4500007, 4, 769, -1, 0, 0, False) /* Dragonsblood */
     , (4500007, 4, 773, -1, 0, 0, False) /* Henbane */
     , (4500007, 4, 767, -1, 0, 0, False) /* Comfrey */
     , (4500007, 4, 781, -1, 0, 0, False) /* Yarrow */
     , (4500007, 4, 779, -1, 0, 0, False) /* Vervain */
     , (4500007, 4, 777, -1, 0, 0, False) /* Myrrh */
     , (4500007, 4, 782, -1, 0, 0, False) /* Powdered Agate */
     , (4500007, 4, 783, -1, 0, 0, False) /* Powdered Amber */
     , (4500007, 4, 784, -1, 0, 0, False) /* Powdered Azurite */
     , (4500007, 4, 785, -1, 0, 0, False) /* Powdered Bloodstone */
     , (4500007, 4, 786, -1, 0, 0, False) /* Powdered Carnelian */
     , (4500007, 4, 626, -1, 0, 0, False) /* Powdered Hematite */
     , (4500007, 4, 787, -1, 0, 0, False) /* Powdered Lapis Lazuli */
     , (4500007, 4, 788, -1, 0, 0, False) /* Powdered Malachite */
     , (4500007, 4, 789, -1, 0, 0, False) /* Powdered Moonstone */
     , (4500007, 4, 790, -1, 0, 0, False) /* Powdered Onyx */
     , (4500007, 4, 791, -1, 0, 0, False) /* Powdered Quartz */
     , (4500007, 4, 792, -1, 0, 0, False) /* Powdered Turquoise */
     , (4500007, 4, 753, -1, 0, 0, False) /* Brimstone */
     , (4500007, 4, 754, -1, 0, 0, False) /* Cadmia */
     , (4500007, 4, 755, -1, 0, 0, False) /* Cinnabar */
     , (4500007, 4, 756, -1, 0, 0, False) /* Cobalt */
     , (4500007, 4, 757, -1, 0, 0, False) /* Colcothar */
     , (4500007, 4, 758, -1, 0, 0, False) /* Gypsum */
     , (4500007, 4, 759, -1, 0, 0, False) /* Quicksilver */
     , (4500007, 4, 760, -1, 0, 0, False) /* Realgar */
     , (4500007, 4, 761, -1, 0, 0, False) /* Stibnite */
     , (4500007, 4, 762, -1, 0, 0, False) /* Turpeth */
     , (4500007, 4, 763, -1, 0, 0, False) /* Verdigris */
     , (4500007, 4, 764, -1, 0, 0, False) /* Vitriol */
     , (4500007, 4, 749, -1, 0, 0, False) /* Poplar Talisman */
     , (4500007, 4, 742, -1, 0, 0, False) /* Blackthorn Talisman */
     , (4500007, 4, 752, -1, 0, 0, False) /* Yew Talisman */
     , (4500007, 4, 747, -1, 0, 0, False) /* Hemlock Talisman */
     , (4500007, 4, 627, -1, 0, 0, False) /* Alder Talisman */
     , (4500007, 4, 744, -1, 0, 0, False) /* Ebony Talisman */
     , (4500007, 4, 741, -1, 0, 0, False) /* Birch Talisman */
     , (4500007, 4, 740, -1, 0, 0, False) /* Ashwood Talisman */
     , (4500007, 4, 745, -1, 0, 0, False) /* Elder Talisman */
     , (4500007, 4, 750, -1, 0, 0, False) /* Rowan Talisman */
     , (4500007, 4, 751, -1, 0, 0, False) /* Willow Talisman */
     , (4500007, 4, 743, -1, 0, 0, False) /* Cedar Talisman */
     , (4500007, 4, 748, -1, 0, 0, False) /* Oak Talisman */
     , (4500007, 4, 746, -1, 0, 0, False) /* Hazel Talisman */
     , (4500007, 4, 1650, -1, 0, 0, False) /* Red Taper */
     , (4500007, 4, 1649, -1, 0, 0, False) /* Pink Taper */
     , (4500007, 4, 1648, -1, 0, 0, False) /* Orange Taper */
     , (4500007, 4, 1653, -1, 0, 0, False) /* Yellow Taper */
     , (4500007, 4, 1645, -1, 0, 0, False) /* Green Taper */
     , (4500007, 4, 1654, -1, 0, 0, False) /* Turquoise Taper */
     , (4500007, 4, 1643, -1, 0, 0, False) /* Blue Taper */
     , (4500007, 4, 1647, -1, 0, 0, False) /* Indigo Taper */
     , (4500007, 4, 1651, -1, 0, 0, False) /* Violet Taper */
     , (4500007, 4, 1644, -1, 0, 0, False) /* Brown Taper */
     , (4500007, 4, 1652, -1, 0, 0, False) /* White Taper */
     , (4500007, 4, 1646, -1, 0, 0, False) /* Grey Taper */
     , (4500007, 4, 27331, -1, 0, 0, False) /* Minor Mana Stone */
     , (4500007, 4, 2434, -1, 0, 0, False) /* Lesser Mana Stone */
     , (4500007, 4, 2435, -1, 0, 0, False) /* Mana Stone */
     , (4500007, 4, 27330, -1, 0, 0, False) /* Moderate Mana Stone */
     , (4500007, 4, 2436, -1, 0, 0, False) /* Greater Mana Stone */
     , (4500007, 4, 4612, -1, 0, 0, False) /* Tiny Mana Charge */
     , (4500007, 4, 4613, -1, 0, 0, False) /* Small Mana Charge */
     , (4500007, 4, 4614, -1, 0, 0, False) /* Moderate Mana Charge */
     , (4500007, 4, 4615, -1, 0, 0, False) /* High Mana Charge */
     , (4500007, 4, 4616, -1, 0, 0, False) /* Great Mana Charge */
     , (4500007, 4, 20179, -1, 0, 0, False) /* Superb Mana Charge */
     , (4500007, 4, 9060, -1, 0, 0, False) /* Titan Mana Charge */
     , (4500007, 4, 2621, -1, 0, 0, False) /* Trade Note (100) */
     , (4500007, 4, 2622, -1, 0, 0, False) /* Trade Note (500) */
     , (4500007, 4, 2623, -1, 0, 0, False) /* Trade Note (1,000) */
     , (4500007, 4, 2624, -1, 0, 0, False) /* Trade Note (5,000) */
     , (4500007, 4, 2625, -1, 0, 0, False) /* Trade Note (10,000) */
     , (4500007, 4, 2626, -1, 0, 0, False) /* Trade Note (50,000) */
     , (4500007, 4, 2627, -1, 0, 0, False) /* Trade Note (100,000) */
     , (4500007, 4, 20628, -1, 0, 0, False) /* Trade Note (150,000) */
     , (4500007, 4, 20629, -1, 0, 0, False) /* Trade Note (200,000) */
     , (4500007, 4, 20630, -1, 0, 0, False) /* Trade Note (250,000) */
     , (4500007, 4, 8180, -1, 0, 0, False) /* Evaporate All Magic Other */
     , (4500007, 4, 8181, -1, 0, 0, False) /* Extinguish All Magic Other */
     , (4500007, 4, 8182, -1, 0, 0, False) /* Cleanse All Magic Other */
     , (4500007, 4, 8183, -1, 0, 0, False) /* Devour All Magic Other */
     , (4500007, 4, 8184, -1, 0, 0, False) /* Purge All Magic Other */
     , (4500007, 4, 8185, -1, 0, 0, False) /* Nullify All Magic Other */
     , (4500007, 4, 8329, -1, 0, 0, False) /* Lead Pea */
     , (4500007, 4, 8328, -1, 0, 0, False) /* Iron Pea */
     , (4500007, 4, 8326, -1, 0, 0, False) /* Copper Pea */
     , (4500007, 4, 8331, -1, 0, 0, False) /* Silver Pea */
     , (4500007, 4, 8327, -1, 0, 0, False) /* Gold Pea */
     , (4500007, 4, 8330, -1, 0, 0, False) /* Pyreal Pea */
     , (4500007, 4, 8294, -1, 0, 0, False) /* Hyssop Pea */
     , (4500007, 4, 8295, -1, 0, 0, False) /* Mandrake Pea */
     , (4500007, 4, 8298, -1, 0, 0, False) /* Saffron Pea */
     , (4500007, 4, 8287, -1, 0, 0, False) /* Damiana Pea */
     , (4500007, 4, 8296, -1, 0, 0, False) /* Mugwort Pea */
     , (4500007, 4, 8285, -1, 0, 0, False) /* Bistort Pea */
     , (4500007, 4, 8300, -1, 0, 0, False) /* Wormwood Pea */
     , (4500007, 4, 8284, -1, 0, 0, False) /* Amaranth Pea */
     , (4500007, 4, 8291, -1, 0, 0, False) /* Ginseng Pea */
     , (4500007, 4, 8292, -1, 0, 0, False) /* Hawthorn Pea */
     , (4500007, 4, 8289, -1, 0, 0, False) /* Eyebright Pea */
     , (4500007, 4, 8290, -1, 0, 0, False) /* Frankincense Pea */
     , (4500007, 4, 8288, -1, 0, 0, False) /* Dragonsblood Pea */
     , (4500007, 4, 8293, -1, 0, 0, False) /* Henbane Pea */
     , (4500007, 4, 8286, -1, 0, 0, False) /* Comfrey Pea */
     , (4500007, 4, 8301, -1, 0, 0, False) /* Yarrow Pea */
     , (4500007, 4, 8299, -1, 0, 0, False) /* Vervain Pea */
     , (4500007, 4, 8297, -1, 0, 0, False) /* Myrrh Pea */
     , (4500007, 4, 8314, -1, 0, 0, False) /* Powdered Agate Pea */
     , (4500007, 4, 8315, -1, 0, 0, False) /* Powdered Amber Pea */
     , (4500007, 4, 8316, -1, 0, 0, False) /* Powdered Azurite Pea */
     , (4500007, 4, 8317, -1, 0, 0, False) /* Powdered Bloodstone Pea */
     , (4500007, 4, 8318, -1, 0, 0, False) /* Powdered Carnelian Pea */
     , (4500007, 4, 8319, -1, 0, 0, False) /* Powdered Hematite Pea */
     , (4500007, 4, 8320, -1, 0, 0, False) /* Powdered Lapis Lazuli Pea */
     , (4500007, 4, 8321, -1, 0, 0, False) /* Powdered Malachite Pea */
     , (4500007, 4, 8322, -1, 0, 0, False) /* Powdered Moonstone Pea */
     , (4500007, 4, 8323, -1, 0, 0, False) /* Powdered Onyx Pea */
     , (4500007, 4, 8324, -1, 0, 0, False) /* Powdered Quartz Pea */
     , (4500007, 4, 8325, -1, 0, 0, False) /* Powdered Turquoise Pea */
     , (4500007, 4, 8302, -1, 0, 0, False) /* Brimstone Pea */
     , (4500007, 4, 8303, -1, 0, 0, False) /* Cadmia Pea */
     , (4500007, 4, 8304, -1, 0, 0, False) /* Cinnabar Pea */
     , (4500007, 4, 8305, -1, 0, 0, False) /* Cobalt Pea */
     , (4500007, 4, 8306, -1, 0, 0, False) /* Colcothar Pea */
     , (4500007, 4, 8307, -1, 0, 0, False) /* Gypsum Pea */
     , (4500007, 4, 8308, -1, 0, 0, False) /* Quicksilver Pea */
     , (4500007, 4, 8309, -1, 0, 0, False) /* Realgar Pea */
     , (4500007, 4, 8310, -1, 0, 0, False) /* Stibnite Pea */
     , (4500007, 4, 8311, -1, 0, 0, False) /* Turpeth Pea */
     , (4500007, 4, 8312, -1, 0, 0, False) /* Verdigris Pea */
     , (4500007, 4, 8313, -1, 0, 0, False) /* Vitriol Pea */
     , (4500007, 4, 8342, -1, 0, 0, False) /* Poplar Pea */
     , (4500007, 4, 8335, -1, 0, 0, False) /* Blackthorn Pea */
     , (4500007, 4, 8345, -1, 0, 0, False) /* Yew Pea */
     , (4500007, 4, 8340, -1, 0, 0, False) /* Hemlock Pea */
     , (4500007, 4, 8332, -1, 0, 0, False) /* Alder Pea */
     , (4500007, 4, 8337, -1, 0, 0, False) /* Ebony Pea */
     , (4500007, 4, 8334, -1, 0, 0, False) /* Birch Pea */
     , (4500007, 4, 8333, -1, 0, 0, False) /* Ashwood Pea */
     , (4500007, 4, 8338, -1, 0, 0, False) /* Elder Pea */
     , (4500007, 4, 8343, -1, 0, 0, False) /* Rowan Pea */
     , (4500007, 4, 8344, -1, 0, 0, False) /* Willow Pea */
     , (4500007, 4, 8336, -1, 0, 0, False) /* Cedar Pea */
     , (4500007, 4, 8341, -1, 0, 0, False) /* Oak Pea */
     , (4500007, 4, 8339, -1, 0, 0, False) /* Hazel Pea */
     , (4500007, 4, 8353, -1, 0, 0, False) /* Red Pea */
     , (4500007, 4, 8352, -1, 0, 0, False) /* Pink Pea */
     , (4500007, 4, 8351, -1, 0, 0, False) /* Orange Pea */
     , (4500007, 4, 8357, -1, 0, 0, False) /* Yellow Pea */
     , (4500007, 4, 8348, -1, 0, 0, False) /* Green Pea */
     , (4500007, 4, 8354, -1, 0, 0, False) /* Turquoise Pea */
     , (4500007, 4, 8346, -1, 0, 0, False) /* Blue Pea */
     , (4500007, 4, 8350, -1, 0, 0, False) /* Indigo Pea */
     , (4500007, 4, 8355, -1, 0, 0, False) /* Violet Pea */
     , (4500007, 4, 8347, -1, 0, 0, False) /* Brown Pea */
     , (4500007, 4, 8356, -1, 0, 0, False) /* White Pea */
     , (4500007, 4, 8349, -1, 0, 0, False) /* Grey Pea */
     , (4500007, 4, 8283, -1, 0, 0, False) /* Splitting Tool */
     , (4500007, 4, 4747, -1, 0, 0, False) /* Alembic */
     , (4500007, 4, 4748, -1, 0, 0, False) /* Aqua Incanta */
     , (4500007, 4, 4751, -1, 0, 0, False) /* Mortar and Pestle */
     , (4500007, 4, 5338, -1, 0, 0, False) /* Neutral Balm */
     , (4500007, 4, 9342, -1, 0, 0, False) /* Concentrated Aqua Incanta */
     , (4500007, 4, 9379, -1, 0, 0, False) /* Eye Dropper */
     , (4500007, 4, 2472, -1, 0, 0, False) /* Wand */
     , (4500007, 4, 2366, -1, 0, 0, False) /* Orb */
     , (4500007, 4, 2547, -1, 0, 0, False) /* Staff */
     , (4500007, 4, 8973, -1, 0, 0, False) /* Al-Arqas Portal Gem */
     , (4500007, 4, 8976, -1, 0, 0, False) /* Holtburg Portal Gem */
     , (4500007, 4, 8977, -1, 0, 0, False) /* Lytelthorpe Portal Gem */
     , (4500007, 4, 8978, -1, 0, 0, False) /* Nanto Portal Gem */
     , (4500007, 4, 8979, -1, 0, 0, False) /* Rithwic Portal Gem */
     , (4500007, 4, 8980, -1, 0, 0, False) /* Samsur Portal Gem */
     , (4500007, 4, 8981, -1, 0, 0, False) /* Shoushi Portal Gem */
     , (4500007, 4, 8983, -1, 0, 0, False) /* Yanshi Portal Gem */
     , (4500007, 4, 8984, -1, 0, 0, False) /* Yaraq Portal Gem */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500007, 1, 33557175)
     , (4500007, 2, 150995136)
     , (4500007, 3, 536871030)
     , (4500007, 4, 805306380)
     , (4500007, 6, 67113280)
     , (4500007, 7, 268436601)
     , (4500007, 8, 100671756)
     , (4500007, 32, 380);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500007, 1, 5)
     , (4500007, 2, 0)
     , (4500007, 3, 0.16)
     , (4500007, 4, 5)
     , (4500007, 5, 1)
     , (4500007, 11, 300)
     , (4500007, 12, 0.7)
     , (4500007, 13, 0.9)
     , (4500007, 14, 1)
     , (4500007, 15, 1.1)
     , (4500007, 16, 0.4)
     , (4500007, 17, 0.4)
     , (4500007, 18, 1)
     , (4500007, 19, 0.6)
     , (4500007, 37, 1)
     , (4500007, 38, 1.4)
     , (4500007, 39, 1.25)
     , (4500007, 54, 3)
     , (4500007, 64, 1)
     , (4500007, 65, 1)
     , (4500007, 66, 1)
     , (4500007, 67, 1)
     , (4500007, 68, 1)
     , (4500007, 69, 1)
     , (4500007, 70, 1)
     , (4500007, 71, 1)
     , (4500007, 72, 1)
     , (4500007, 73, 1)
     , (4500007, 74, 1)
     , (4500007, 75, 1)
     , (4500007, 104, 10)
     , (4500007, 125, 1);

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500007, 1, 16)
     , (4500007, 2, 57)
     , (4500007, 3, 8)
     , (4500007, 6, -1)
     , (4500007, 7, -1)
     , (4500007, 8, 120)
     , (4500007, 16, 32)
     , (4500007, 25, 111)
     , (4500007, 27, 0)
     , (4500007, 74, 76328960)
     , (4500007, 75, 0)
     , (4500007, 76, 1000000)
     , (4500007, 93, 2098200)
     , (4500007, 126, 50000)
     , (4500007, 127, 45000)
     , (4500007, 133, 4)
     , (4500007, 134, 16)
     , (4500007, 146, 2134);

INSERT INTO `weenie_properties_skill` (`object_Id`, `type`, `level_From_P_P`, `s_a_c`, `p_p`, `init_Level`, `resistance_At_Last_Check`, `last_Used_Time`)
VALUES (4500007, 33, 0, 3, 0, 100, 0, 1565.07205354721);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500007, 1, 'Aun Tahirua the Elder Shaman')
     , (4500007, 5, 'Elder Shaman')
     , (4500007, 24, 'Candeth Keep');

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 1, NULL, NULL, NULL, NULL, 1, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Welcome to the marketplace, friend of the Aun. I have scarabs, herbs and tapers for every spell you know.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.25, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'May the spirits walk beside you.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.5, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Count your components before you travel, not after.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.75, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Return when your pouch is light.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 1, NULL, NULL, NULL, NULL, 2, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Magic is a river, friend. Drink from it, but do not stand in its way.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.25, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Yes, this has a use.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.5, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'I will find a place for this.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.75, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'The spirits are pleased with this one.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 1, NULL, NULL, NULL, NULL, 3, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'You bring me many good things.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.25, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Treat it with respect and it will answer you.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.5, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Keep your enemies far away and your scarabs close.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.75, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'A wise choice. Even an elder runs short of tapers.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 1, NULL, NULL, NULL, NULL, 4, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 10, 0, 1, NULL, 'Do you hear them? The spirits whisper that you should have bought two.', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.125, NULL, NULL, NULL, NULL, 5, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 5, 0, 1, 318767229, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`, `style`, `substyle`, `quest`, `vendor_Type`, `min_Health`, `max_Health`)
VALUES (4500007, 2, 0.25, NULL, NULL, NULL, NULL, 5, NULL, NULL);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `motion`, `message`, `test_String`, `min`, `max`, `min_64`, `max_64`, `min_Dbl`, `max_Dbl`, `stat`, `display`, `amount`, `amount_64`, `hero_X_P_64`, `percent`, `spell_Id`, `wealth_Rating`, `treasure_Class`, `treasure_Type`, `p_Script`, `sound`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (@parent_id, 0, 5, 0, 1, 318767235, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL);
