-- Luminarch: lessons. What the Professor of Creature Magic (53382) teaches, one lesson for each level of spells. See Luminarch/LESSONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500011;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500011, 'lum4500011-lessoncreature1', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500011, 1, 8192) /* ItemType - Writable */
     , (4500011, 5, 0) /* EncumbranceVal */
     , (4500011, 16, 1) /* ItemUseable - No */
     , (4500011, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500011, 19, 5000) /* Value */
     , (4500011, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500011, 22, False) /* Inscribable */
     , (4500011, 51, True) /* VendorService */
     , (4500011, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500011, 1, 'Creature Magic I') /* Name */
     , (4500011, 16, 'Teaches the 133 Creature spells of level 1 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500011, 1, 0x02000155) /* Setup */
     , (4500011, 3, 0x20000014) /* SoundTable */
     , (4500011, 8, 0x0600336A) /* Icon */
     , (4500011, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500011, 50, 0x06006C34) /* IconOverlay - 1 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500011, 1769, 2) /* Alchemy Ineptitude Other I */
     , (4500011, 1757, 2) /* Alchemy Mastery Other I */
     , (4500011, 1763, 2) /* Alchemy Mastery Self I */
     , (4500011, 696, 2) /* Arcane Benightedness Other I */
     , (4500011, 684, 2) /* Arcane Enlightenment Other I */
     , (4500011, 678, 2) /* Arcane Enlightenment Self I */
     , (4500011, 3506, 2) /* Arcanum Enlightenment I */
     , (4500011, 3499, 2) /* Arcanum Salvaging Self I */
     , (4500011, 702, 2) /* Armor Tinkering Expertise Self I */
     , (4500011, 708, 2) /* Armor Tinkering Expertise Other I */
     , (4500011, 720, 2) /* Armor Tinkering Ignorance Other I */
     , (4500011, 304, 2) /* Light Weapon Ineptitude Other I */
     , (4500011, 298, 2) /* Light Weapon Mastery Self I */
     , (4500011, 292, 2) /* Light Weapon Mastery Other I */
     , (4500011, 473, 2) /* Missile Weapon Ineptitude Other I */
     , (4500011, 467, 2) /* Missile Weapon Mastery Self I */
     , (4500011, 461, 2) /* Missile Weapon Mastery Other I */
     , (4500011, 1721, 2) /* Cooking Ineptitude Other I */
     , (4500011, 1715, 2) /* Cooking Mastery Self I */
     , (4500011, 1709, 2) /* Cooking Mastery Other I */
     , (4500011, 569, 2) /* Creature Enchantment Ineptitude Other I */
     , (4500011, 563, 2) /* Creature Enchantment Mastery Other I */
     , (4500011, 557, 2) /* Creature Enchantment Mastery Self I */
     , (4500011, 328, 2) /* Finesse Weapon Ineptitude Other I */
     , (4500011, 322, 2) /* Finesse Weapon Mastery Self I */
     , (4500011, 316, 2) /* Finesse Weapon Mastery Other I */
     , (4500011, 868, 2) /* Deception Ineptitude Other I */
     , (4500011, 850, 2) /* Deception Mastery Self I */
     , (4500011, 856, 2) /* Deception Mastery Other I */
     , (4500011, 262, 2) /* Defenselessness Other I */
     , (4500011, 5763, 2) /* Dirty Fighting Ineptitude Other I */
     , (4500011, 5771, 2) /* Dirty Fighting Mastery Other I */
     , (4500011, 5779, 2) /* Dirty Fighting Mastery Self I */
     , (4500011, 5787, 2) /* Dual Wield Ineptitude Other I */
     , (4500011, 5795, 2) /* Dual Wield Mastery Other I */
     , (4500011, 5803, 2) /* Dual Wield Mastery Self I */
     , (4500011, 964, 2) /* Faithlessness Other I */
     , (4500011, 952, 2) /* Fealty Other I */
     , (4500011, 946, 2) /* Fealty Self I */
     , (4500011, 1463, 2) /* Feeblemind Other I */
     , (4500011, 1745, 2) /* Fletching Ineptitude Other I */
     , (4500011, 1733, 2) /* Fletching Mastery Other I */
     , (4500011, 1739, 2) /* Fletching Mastery Self I */
     , (4500011, 892, 2) /* Healing Ineptitude Other I */
     , (4500011, 880, 2) /* Healing Mastery Other I */
     , (4500011, 874, 2) /* Healing Mastery Self I */
     , (4500011, 250, 2) /* Impregnability Other I */
     , (4500011, 256, 2) /* Impregnability Self I */
     , (4500011, 17, 2) /* Invulnerability Other I */
     , (4500011, 18, 2) /* Invulnerability Self I */
     , (4500011, 593, 2) /* Item Enchantment Ineptitude Other I */
     , (4500011, 587, 2) /* Item Enchantment Mastery Other I */
     , (4500011, 581, 2) /* Item Enchantment Mastery Self I */
     , (4500011, 732, 2) /* Item Tinkering Expertise Other I */
     , (4500011, 726, 2) /* Item Tinkering Expertise Self I */
     , (4500011, 744, 2) /* Item Tinkering Ignorance Other I */
     , (4500011, 1012, 2) /* Jumping Ineptitude Other I */
     , (4500011, 970, 2) /* Jumping Mastery Self I */
     , (4500011, 976, 2) /* Jumping Mastery Other I */
     , (4500011, 1000, 2) /* Leaden Feet Other I */
     , (4500011, 916, 2) /* Leadership Ineptitude Other I */
     , (4500011, 904, 2) /* Leadership Mastery Other I */
     , (4500011, 898, 2) /* Leadership Mastery Self I */
     , (4500011, 623, 2) /* Life Magic Ineptitude Other I */
     , (4500011, 611, 2) /* Life Magic Mastery Other I */
     , (4500011, 605, 2) /* Life Magic Mastery Self I */
     , (4500011, 940, 2) /* Lockpick Ineptitude Other I */
     , (4500011, 928, 2) /* Lockpick Mastery Other I */
     , (4500011, 922, 2) /* Lockpick Mastery Self I */
     , (4500011, 756, 2) /* Magic Item Tinkering Expertise Other I */
     , (4500011, 750, 2) /* Magic Item Tinkering Expertise Self I */
     , (4500011, 768, 2) /* Magic Item Tinkering Ignorance Other I */
     , (4500011, 268, 2) /* Magic Resistance Other I */
     , (4500011, 274, 2) /* Magic Resistance Self I */
     , (4500011, 280, 2) /* Magic Yield Other I */
     , (4500011, 672, 2) /* Mana Conversion Ineptitude Other I */
     , (4500011, 659, 2) /* Mana Conversion Mastery Other I */
     , (4500011, 653, 2) /* Mana Conversion Mastery Self I */
     , (4500011, 804, 2) /* Monster Attunement Other I */
     , (4500011, 798, 2) /* Monster Attunement Self I */
     , (4500011, 817, 2) /* Monster Unfamiliarity Other I */
     , (4500011, 830, 2) /* Person Attunement Other I */
     , (4500011, 824, 2) /* Person Attunement Self I */
     , (4500011, 843, 2) /* Person Unfamiliarity Other I */
     , (4500011, 5811, 2) /* Recklessness Ineptitude Other I */
     , (4500011, 5827, 2) /* Recklessness Mastery Self I */
     , (4500011, 5819, 2) /* Recklessness Mastery Other I */
     , (4500011, 5835, 2) /* Shield Ineptitude Other I */
     , (4500011, 5851, 2) /* Shield Mastery Self I */
     , (4500011, 5843, 2) /* Shield Mastery Other I */
     , (4500011, 5859, 2) /* Sneak Attack Ineptitude Other I */
     , (4500011, 5867, 2) /* Sneak Attack Mastery Other I */
     , (4500011, 5875, 2) /* Sneak Attack Mastery Self I */
     , (4500011, 988, 2) /* Sprint Other I */
     , (4500011, 982, 2) /* Sprint Self I */
     , (4500011, 424, 2) /* Heavy Weapon Ineptitude Other I */
     , (4500011, 418, 2) /* Heavy Weapon Mastery Self I */
     , (4500011, 412, 2) /* Heavy Weapon Mastery Other I */
     , (4500011, 5075, 2) /* Two Handed Combat Ineptitude Other I */
     , (4500011, 5091, 2) /* Two Handed Combat Mastery Other I */
     , (4500011, 5099, 2) /* Two Handed Combat Mastery Self I */
     , (4500011, 5419, 2) /* Void Magic Ineptitude Other I */
     , (4500011, 5403, 2) /* Void Magic Mastery Other I */
     , (4500011, 5411, 2) /* Void Magic Mastery Self I */
     , (4500011, 15, 2) /* Vulnerability Other I */
     , (4500011, 647, 2) /* War Magic Ineptitude Other I */
     , (4500011, 635, 2) /* War Magic Mastery Other I */
     , (4500011, 629, 2) /* War Magic Mastery Self I */
     , (4500011, 780, 2) /* Weapon Tinkering Expertise Other I */
     , (4500011, 774, 2) /* Weapon Tinkering Expertise Self I */
     , (4500011, 792, 2) /* Weapon Tinkering Ignorance Other I */
     , (4500011, 1439, 2) /* Bafflement Other I */
     , (4500011, 1391, 2) /* Clumsiness Other I */
     , (4500011, 1379, 2) /* Coordination Other I */
     , (4500011, 1373, 2) /* Coordination Self I */
     , (4500011, 1355, 2) /* Endurance Other I */
     , (4500011, 1349, 2) /* Endurance Self I */
     , (4500011, 1427, 2) /* Focus Other I */
     , (4500011, 1421, 2) /* Focus Self I */
     , (4500011, 1367, 2) /* Frailty Other I */
     , (4500011, 1403, 2) /* Quickness Other I */
     , (4500011, 1397, 2) /* Quickness Self I */
     , (4500011, 1415, 2) /* Slowness Other I */
     , (4500011, 1, 2) /* Strength Other I */
     , (4500011, 2, 2) /* Strength Self I */
     , (4500011, 3, 2) /* Weakness Other I */
     , (4500011, 1451, 2) /* Willpower Other I */
     , (4500011, 1445, 2) /* Willpower Self I */
     , (4500011, 1888, 2) /* Evaporate Creature Magic Self */
     , (4500011, 1885, 2) /* Evaporate Creature Magic Other */
     , (4500011, 6108, 2) /* Summoning Mastery Other I */
     , (4500011, 6116, 2) /* Summoning Mastery Self I */
     , (4500011, 6129, 2) /* Summoning Ineptitude Other I */;

DELETE FROM `weenie` WHERE `class_Id` = 4500012;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500012, 'lum4500012-lessoncreature2', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500012, 1, 8192) /* ItemType - Writable */
     , (4500012, 5, 0) /* EncumbranceVal */
     , (4500012, 16, 1) /* ItemUseable - No */
     , (4500012, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500012, 19, 20000) /* Value */
     , (4500012, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500012, 22, False) /* Inscribable */
     , (4500012, 51, True) /* VendorService */
     , (4500012, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500012, 1, 'Creature Magic II') /* Name */
     , (4500012, 16, 'Teaches the 133 Creature spells of level 2 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500012, 1, 0x02000155) /* Setup */
     , (4500012, 3, 0x20000014) /* SoundTable */
     , (4500012, 8, 0x0600336A) /* Icon */
     , (4500012, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500012, 50, 0x06006C35) /* IconOverlay - 2 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500012, 1770, 2) /* Alchemy Ineptitude Other II */
     , (4500012, 1758, 2) /* Alchemy Mastery Other II */
     , (4500012, 1764, 2) /* Alchemy Mastery Self II */
     , (4500012, 697, 2) /* Arcane Benightedness Other II */
     , (4500012, 685, 2) /* Arcane Enlightenment Other II */
     , (4500012, 679, 2) /* Arcane Enlightenment Self II */
     , (4500012, 3507, 2) /* Arcanum Enlightenment II */
     , (4500012, 3500, 2) /* Arcanum Salvaging Self II */
     , (4500012, 703, 2) /* Armor Tinkering Expertise Self II */
     , (4500012, 709, 2) /* Armor Tinkering Expertise Other II */
     , (4500012, 721, 2) /* Armor Tinkering Ignorance Other II */
     , (4500012, 305, 2) /* Light Weapon Ineptitude Other II */
     , (4500012, 299, 2) /* Light Weapon Mastery Self II */
     , (4500012, 293, 2) /* Light Weapon Mastery Other II */
     , (4500012, 474, 2) /* Missile Weapon Ineptitude Other II */
     , (4500012, 468, 2) /* Missile Weapon Mastery Self II */
     , (4500012, 462, 2) /* Missile Weapon Mastery Other II */
     , (4500012, 1722, 2) /* Cooking Ineptitude Other II */
     , (4500012, 1716, 2) /* Cooking Mastery Self II */
     , (4500012, 1710, 2) /* Cooking Mastery Other II */
     , (4500012, 570, 2) /* Creature Enchantment Ineptitude Other II */
     , (4500012, 564, 2) /* Creature Enchantment Mastery Other II */
     , (4500012, 558, 2) /* Creature Enchantment Mastery Self II */
     , (4500012, 329, 2) /* Finesse Weapon Ineptitude Other II */
     , (4500012, 323, 2) /* Finesse Weapon Mastery Self II */
     , (4500012, 317, 2) /* Finesse Weapon Mastery Other II */
     , (4500012, 869, 2) /* Deception Ineptitude Other II */
     , (4500012, 851, 2) /* Deception Mastery Self II */
     , (4500012, 857, 2) /* Deception Mastery Other II */
     , (4500012, 263, 2) /* Defenselessness Other II */
     , (4500012, 5764, 2) /* Dirty Fighting Ineptitude Other II */
     , (4500012, 5772, 2) /* Dirty Fighting Mastery Other II */
     , (4500012, 5780, 2) /* Dirty Fighting Mastery Self II */
     , (4500012, 5788, 2) /* Dual Wield Ineptitude Other II */
     , (4500012, 5796, 2) /* Dual Wield Mastery Other II */
     , (4500012, 5804, 2) /* Dual Wield Mastery Self II */
     , (4500012, 965, 2) /* Faithlessness Other II */
     , (4500012, 953, 2) /* Fealty Other II */
     , (4500012, 947, 2) /* Fealty Self II */
     , (4500012, 1464, 2) /* Feeblemind Other II */
     , (4500012, 1746, 2) /* Fletching Ineptitude Other II */
     , (4500012, 1734, 2) /* Fletching Mastery Other II */
     , (4500012, 1740, 2) /* Fletching Mastery Self II */
     , (4500012, 893, 2) /* Healing Ineptitude Other II */
     , (4500012, 881, 2) /* Healing Mastery Other II */
     , (4500012, 875, 2) /* Healing Mastery Self II */
     , (4500012, 251, 2) /* Impregnability Other II */
     , (4500012, 257, 2) /* Impregnability Self II */
     , (4500012, 240, 2) /* Invulnerability Other II */
     , (4500012, 245, 2) /* Invulnerability Self II */
     , (4500012, 594, 2) /* Item Enchantment Ineptitude Other II */
     , (4500012, 588, 2) /* Item Enchantment Mastery Other II */
     , (4500012, 582, 2) /* Item Enchantment Mastery Self II */
     , (4500012, 733, 2) /* Item Tinkering Expertise Other II */
     , (4500012, 727, 2) /* Item Tinkering Expertise Self II */
     , (4500012, 745, 2) /* Item Tinkering Ignorance Other II */
     , (4500012, 1013, 2) /* Jumping Ineptitude Other II */
     , (4500012, 971, 2) /* Jumping Mastery Self II */
     , (4500012, 977, 2) /* Jumping Mastery Other II */
     , (4500012, 1001, 2) /* Leaden Feet Other II */
     , (4500012, 917, 2) /* Leadership Ineptitude Other II */
     , (4500012, 905, 2) /* Leadership Mastery Other II */
     , (4500012, 899, 2) /* Leadership Mastery Self II */
     , (4500012, 624, 2) /* Life Magic Ineptitude Other II */
     , (4500012, 612, 2) /* Life Magic Mastery Other II */
     , (4500012, 606, 2) /* Life Magic Mastery Self II */
     , (4500012, 941, 2) /* Lockpick Ineptitude Other II */
     , (4500012, 929, 2) /* Lockpick Mastery Other II */
     , (4500012, 923, 2) /* Lockpick Mastery Self II */
     , (4500012, 757, 2) /* Magic Item Tinkering Expertise Other II */
     , (4500012, 751, 2) /* Magic Item Tinkering Expertise Self II */
     , (4500012, 769, 2) /* Magic Item Tinkering Ignorance Other II */
     , (4500012, 269, 2) /* Magic Resistance Other II */
     , (4500012, 275, 2) /* Magic Resistance Self II */
     , (4500012, 281, 2) /* Magic Yield Other II */
     , (4500012, 673, 2) /* Mana Conversion Ineptitude Other II */
     , (4500012, 660, 2) /* Mana Conversion Mastery Other II */
     , (4500012, 654, 2) /* Mana Conversion Mastery Self II */
     , (4500012, 805, 2) /* Monster Attunement Other II */
     , (4500012, 799, 2) /* Monster Attunement Self II */
     , (4500012, 818, 2) /* Monster Unfamiliarity Other II */
     , (4500012, 831, 2) /* Person Attunement Other II */
     , (4500012, 825, 2) /* Person Attunement Self II */
     , (4500012, 844, 2) /* Person Unfamiliarity Other II */
     , (4500012, 5812, 2) /* Recklessness Ineptitude Other II */
     , (4500012, 5828, 2) /* Recklessness Mastery Self II */
     , (4500012, 5820, 2) /* Recklessness Mastery Other II */
     , (4500012, 5836, 2) /* Shield Ineptitude Other II */
     , (4500012, 5852, 2) /* Shield Mastery Self II */
     , (4500012, 5844, 2) /* Shield Mastery Other II */
     , (4500012, 5860, 2) /* Sneak Attack Ineptitude Other II */
     , (4500012, 5868, 2) /* Sneak Attack Mastery Other II */
     , (4500012, 5876, 2) /* Sneak Attack Mastery Self II */
     , (4500012, 989, 2) /* Sprint Other II */
     , (4500012, 983, 2) /* Sprint Self II */
     , (4500012, 425, 2) /* Heavy Weapon Ineptitude Other II */
     , (4500012, 419, 2) /* Heavy Weapon Mastery Self II */
     , (4500012, 413, 2) /* Heavy Weapon Mastery Other II */
     , (4500012, 5076, 2) /* Two Handed Combat Ineptitude Other II */
     , (4500012, 5092, 2) /* Two Handed Combat Mastery Other II */
     , (4500012, 5100, 2) /* Two Handed Combat Mastery Self II */
     , (4500012, 5420, 2) /* Void Magic Ineptitude Other II */
     , (4500012, 5404, 2) /* Void Magic Mastery Other II */
     , (4500012, 5412, 2) /* Void Magic Mastery Self II */
     , (4500012, 230, 2) /* Vulnerability Other II */
     , (4500012, 648, 2) /* War Magic Ineptitude Other II */
     , (4500012, 636, 2) /* War Magic Mastery Other II */
     , (4500012, 630, 2) /* War Magic Mastery Self II */
     , (4500012, 781, 2) /* Weapon Tinkering Expertise Other II */
     , (4500012, 775, 2) /* Weapon Tinkering Expertise Self II */
     , (4500012, 793, 2) /* Weapon Tinkering Ignorance Other II */
     , (4500012, 1440, 2) /* Bafflement Other II */
     , (4500012, 1392, 2) /* Clumsiness Other II */
     , (4500012, 1380, 2) /* Coordination Other II */
     , (4500012, 1374, 2) /* Coordination Self II */
     , (4500012, 1356, 2) /* Endurance Other II */
     , (4500012, 1350, 2) /* Endurance Self II */
     , (4500012, 1428, 2) /* Focus Other II */
     , (4500012, 1422, 2) /* Focus Self II */
     , (4500012, 1368, 2) /* Frailty Other II */
     , (4500012, 1404, 2) /* Quickness Other II */
     , (4500012, 1398, 2) /* Quickness Self II */
     , (4500012, 1416, 2) /* Slowness Other II */
     , (4500012, 1333, 2) /* Strength Other II */
     , (4500012, 1328, 2) /* Strength Self II */
     , (4500012, 1339, 2) /* Weakness Other II */
     , (4500012, 1452, 2) /* Willpower Other II */
     , (4500012, 1446, 2) /* Willpower Self II */
     , (4500012, 1894, 2) /* Extinguish Creature Magic Self */
     , (4500012, 1891, 2) /* Extinguish Creature Magic Other */
     , (4500012, 6109, 2) /* Summoning Mastery Other II */
     , (4500012, 6117, 2) /* Summoning Mastery Self II */
     , (4500012, 6130, 2) /* Summoning Ineptitude Other II */;

DELETE FROM `weenie` WHERE `class_Id` = 4500013;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500013, 'lum4500013-lessoncreature3', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500013, 1, 8192) /* ItemType - Writable */
     , (4500013, 5, 0) /* EncumbranceVal */
     , (4500013, 16, 1) /* ItemUseable - No */
     , (4500013, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500013, 19, 75000) /* Value */
     , (4500013, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500013, 22, False) /* Inscribable */
     , (4500013, 51, True) /* VendorService */
     , (4500013, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500013, 1, 'Creature Magic III') /* Name */
     , (4500013, 16, 'Teaches the 133 Creature spells of level 3 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500013, 1, 0x02000155) /* Setup */
     , (4500013, 3, 0x20000014) /* SoundTable */
     , (4500013, 8, 0x0600336A) /* Icon */
     , (4500013, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500013, 50, 0x06006C36) /* IconOverlay - 3 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500013, 1771, 2) /* Alchemy Ineptitude Other III */
     , (4500013, 1759, 2) /* Alchemy Mastery Other III */
     , (4500013, 1765, 2) /* Alchemy Mastery Self III */
     , (4500013, 698, 2) /* Arcane Benightedness Other III */
     , (4500013, 686, 2) /* Arcane Enlightenment Other III */
     , (4500013, 680, 2) /* Arcane Enlightenment Self III */
     , (4500013, 3508, 2) /* Arcanum Enlightenment III */
     , (4500013, 3501, 2) /* Arcanum Salvaging Self III */
     , (4500013, 704, 2) /* Armor Tinkering Expertise Self III */
     , (4500013, 710, 2) /* Armor Tinkering Expertise Other III */
     , (4500013, 722, 2) /* Armor Tinkering Ignorance Other III */
     , (4500013, 306, 2) /* Light Weapon Ineptitude Other III */
     , (4500013, 300, 2) /* Light Weapon Mastery Self III */
     , (4500013, 294, 2) /* Light Weapon Mastery Other III */
     , (4500013, 475, 2) /* Missile Weapon Ineptitude Other III */
     , (4500013, 469, 2) /* Missile Weapon Mastery Self III */
     , (4500013, 463, 2) /* Missile Weapon Mastery Other III */
     , (4500013, 1723, 2) /* Cooking Ineptitude Other III */
     , (4500013, 1717, 2) /* Cooking Mastery Self III */
     , (4500013, 1711, 2) /* Cooking Mastery Other III */
     , (4500013, 571, 2) /* Creature Enchantment Ineptitude Other III */
     , (4500013, 565, 2) /* Creature Enchantment Mastery Other III */
     , (4500013, 559, 2) /* Creature Enchantment Mastery Self III */
     , (4500013, 330, 2) /* Finesse Weapon Ineptitude Other III */
     , (4500013, 324, 2) /* Finesse Weapon Mastery Self III */
     , (4500013, 318, 2) /* Finesse Weapon Mastery Other III */
     , (4500013, 870, 2) /* Deception Ineptitude Other III */
     , (4500013, 852, 2) /* Deception Mastery Self III */
     , (4500013, 858, 2) /* Deception Mastery Other III */
     , (4500013, 264, 2) /* Defenselessness Other III */
     , (4500013, 5765, 2) /* Dirty Fighting Ineptitude Other III */
     , (4500013, 5773, 2) /* Dirty Fighting Mastery Other III */
     , (4500013, 5781, 2) /* Dirty Fighting Mastery Self III */
     , (4500013, 5789, 2) /* Dual Wield Ineptitude Other III */
     , (4500013, 5797, 2) /* Dual Wield Mastery Other III */
     , (4500013, 5805, 2) /* Dual Wield Mastery Self III */
     , (4500013, 966, 2) /* Faithlessness Other III */
     , (4500013, 954, 2) /* Fealty Other III */
     , (4500013, 948, 2) /* Fealty Self III */
     , (4500013, 1465, 2) /* Feeblemind Other III */
     , (4500013, 1747, 2) /* Fletching Ineptitude Other III */
     , (4500013, 1735, 2) /* Fletching Mastery Other III */
     , (4500013, 1741, 2) /* Fletching Mastery Self III */
     , (4500013, 894, 2) /* Healing Ineptitude Other III */
     , (4500013, 882, 2) /* Healing Mastery Other III */
     , (4500013, 876, 2) /* Healing Mastery Self III */
     , (4500013, 252, 2) /* Impregnability Other III */
     , (4500013, 258, 2) /* Impregnability Self III */
     , (4500013, 241, 2) /* Invulnerability Other III */
     , (4500013, 246, 2) /* Invulnerability Self III */
     , (4500013, 595, 2) /* Item Enchantment Ineptitude Other III */
     , (4500013, 589, 2) /* Item Enchantment Mastery Other III */
     , (4500013, 583, 2) /* Item Enchantment Mastery Self III */
     , (4500013, 734, 2) /* Item Tinkering Expertise Other III */
     , (4500013, 728, 2) /* Item Tinkering Expertise Self III */
     , (4500013, 746, 2) /* Item Tinkering Ignorance Other III */
     , (4500013, 1014, 2) /* Jumping Ineptitude Other III */
     , (4500013, 972, 2) /* Jumping Mastery Self III */
     , (4500013, 978, 2) /* Jumping Mastery Other III */
     , (4500013, 1002, 2) /* Leaden Feet Other III */
     , (4500013, 918, 2) /* Leadership Ineptitude Other III */
     , (4500013, 906, 2) /* Leadership Mastery Other III */
     , (4500013, 900, 2) /* Leadership Mastery Self III */
     , (4500013, 625, 2) /* Life Magic Ineptitude Other III */
     , (4500013, 613, 2) /* Life Magic Mastery Other III */
     , (4500013, 607, 2) /* Life Magic Mastery Self III */
     , (4500013, 942, 2) /* Lockpick Ineptitude Other III */
     , (4500013, 930, 2) /* Lockpick Mastery Other III */
     , (4500013, 924, 2) /* Lockpick Mastery Self III */
     , (4500013, 758, 2) /* Magic Item Tinkering Expertise Other III */
     , (4500013, 752, 2) /* Magic Item Tinkering Expertise Self III */
     , (4500013, 770, 2) /* Magic Item Tinkering Ignorance Other III */
     , (4500013, 270, 2) /* Magic Resistance Other III */
     , (4500013, 276, 2) /* Magic Resistance Self III */
     , (4500013, 282, 2) /* Magic Yield Other III */
     , (4500013, 674, 2) /* Mana Conversion Ineptitude Other III */
     , (4500013, 661, 2) /* Mana Conversion Mastery Other III */
     , (4500013, 655, 2) /* Mana Conversion Mastery Self III */
     , (4500013, 806, 2) /* Monster Attunement Other III */
     , (4500013, 800, 2) /* Monster Attunement Self III */
     , (4500013, 819, 2) /* Monster Unfamiliarity Other III */
     , (4500013, 832, 2) /* Person Attunement Other III */
     , (4500013, 826, 2) /* Person Attunement Self III */
     , (4500013, 845, 2) /* Person Unfamiliarity Other III */
     , (4500013, 5813, 2) /* Recklessness Ineptitude Other III */
     , (4500013, 5829, 2) /* Recklessness Mastery Self III */
     , (4500013, 5821, 2) /* Recklessness Mastery Other III */
     , (4500013, 5837, 2) /* Shield Ineptitude Other III */
     , (4500013, 5853, 2) /* Shield Mastery Self III */
     , (4500013, 5845, 2) /* Shield Mastery Other III */
     , (4500013, 5861, 2) /* Sneak Attack Ineptitude Other III */
     , (4500013, 5869, 2) /* Sneak Attack Mastery Other III */
     , (4500013, 5877, 2) /* Sneak Attack Mastery Self III */
     , (4500013, 990, 2) /* Sprint Other III */
     , (4500013, 984, 2) /* Sprint Self III */
     , (4500013, 426, 2) /* Heavy Weapon Ineptitude Other III */
     , (4500013, 420, 2) /* Heavy Weapon Mastery Self III */
     , (4500013, 414, 2) /* Heavy Weapon Mastery Other III */
     , (4500013, 5077, 2) /* Two Handed Combat Ineptitude Other III */
     , (4500013, 5093, 2) /* Two Handed Combat Mastery Other III */
     , (4500013, 5101, 2) /* Two Handed Combat Mastery Self III */
     , (4500013, 5421, 2) /* Void Magic Ineptitude Other III */
     , (4500013, 5405, 2) /* Void Magic Mastery Other III */
     , (4500013, 5413, 2) /* Void Magic Mastery Self III */
     , (4500013, 231, 2) /* Vulnerability Other III */
     , (4500013, 649, 2) /* War Magic Ineptitude Other III */
     , (4500013, 637, 2) /* War Magic Mastery Other III */
     , (4500013, 631, 2) /* War Magic Mastery Self III */
     , (4500013, 782, 2) /* Weapon Tinkering Expertise Other III */
     , (4500013, 776, 2) /* Weapon Tinkering Expertise Self III */
     , (4500013, 794, 2) /* Weapon Tinkering Ignorance Other III */
     , (4500013, 1441, 2) /* Bafflement Other III */
     , (4500013, 1393, 2) /* Clumsiness Other III */
     , (4500013, 1381, 2) /* Coordination Other III */
     , (4500013, 1375, 2) /* Coordination Self III */
     , (4500013, 1357, 2) /* Endurance Other III */
     , (4500013, 1351, 2) /* Endurance Self III */
     , (4500013, 1429, 2) /* Focus Other III */
     , (4500013, 1423, 2) /* Focus Self III */
     , (4500013, 1369, 2) /* Frailty Other III */
     , (4500013, 1405, 2) /* Quickness Other III */
     , (4500013, 1399, 2) /* Quickness Self III */
     , (4500013, 1417, 2) /* Slowness Other III */
     , (4500013, 1334, 2) /* Strength Other III */
     , (4500013, 1329, 2) /* Strength Self III */
     , (4500013, 1340, 2) /* Weakness Other III */
     , (4500013, 1453, 2) /* Willpower Other III */
     , (4500013, 1447, 2) /* Willpower Self III */
     , (4500013, 1900, 2) /* Cleanse Creature Magic Self */
     , (4500013, 1897, 2) /* Cleanse Creature Magic Other */
     , (4500013, 6110, 2) /* Summoning Mastery Other III */
     , (4500013, 6118, 2) /* Summoning Mastery Self III */
     , (4500013, 6131, 2) /* Summoning Ineptitude Other III */;

DELETE FROM `weenie` WHERE `class_Id` = 4500014;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500014, 'lum4500014-lessoncreature4', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500014, 1, 8192) /* ItemType - Writable */
     , (4500014, 5, 0) /* EncumbranceVal */
     , (4500014, 16, 1) /* ItemUseable - No */
     , (4500014, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500014, 19, 500000) /* Value */
     , (4500014, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500014, 22, False) /* Inscribable */
     , (4500014, 51, True) /* VendorService */
     , (4500014, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500014, 1, 'Creature Magic IV') /* Name */
     , (4500014, 16, 'Teaches the 133 Creature spells of level 4 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500014, 1, 0x02000155) /* Setup */
     , (4500014, 3, 0x20000014) /* SoundTable */
     , (4500014, 8, 0x0600336A) /* Icon */
     , (4500014, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500014, 50, 0x06006C37) /* IconOverlay - 4 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500014, 1772, 2) /* Alchemy Ineptitude Other IV */
     , (4500014, 1760, 2) /* Alchemy Mastery Other IV */
     , (4500014, 1766, 2) /* Alchemy Mastery Self IV */
     , (4500014, 699, 2) /* Arcane Benightedness Other IV */
     , (4500014, 687, 2) /* Arcane Enlightenment Other IV */
     , (4500014, 681, 2) /* Arcane Enlightenment Self IV */
     , (4500014, 3509, 2) /* Arcanum Enlightenment IV */
     , (4500014, 3502, 2) /* Arcanum Salvaging Self IV */
     , (4500014, 705, 2) /* Armor Tinkering Expertise Self IV */
     , (4500014, 711, 2) /* Armor Tinkering Expertise Other IV */
     , (4500014, 723, 2) /* Armor Tinkering Ignorance Other IV */
     , (4500014, 307, 2) /* Light Weapon Ineptitude Other IV */
     , (4500014, 301, 2) /* Light Weapon Mastery Self IV */
     , (4500014, 295, 2) /* Light Weapon Mastery Other IV */
     , (4500014, 476, 2) /* Missile Weapon Ineptitude Other IV */
     , (4500014, 470, 2) /* Missile Weapon Mastery Self IV */
     , (4500014, 464, 2) /* Missile Weapon Mastery Other IV */
     , (4500014, 1724, 2) /* Cooking Ineptitude Other IV */
     , (4500014, 1718, 2) /* Cooking Mastery Self IV */
     , (4500014, 1712, 2) /* Cooking Mastery Other IV */
     , (4500014, 572, 2) /* Creature Enchantment Ineptitude Other IV */
     , (4500014, 566, 2) /* Creature Enchantment Mastery Other IV */
     , (4500014, 560, 2) /* Creature Enchantment Mastery Self IV */
     , (4500014, 331, 2) /* Finesse Weapon Ineptitude Other IV */
     , (4500014, 325, 2) /* Finesse Weapon Mastery Self IV */
     , (4500014, 319, 2) /* Finesse Weapon Mastery Other IV */
     , (4500014, 871, 2) /* Deception Ineptitude Other IV */
     , (4500014, 853, 2) /* Deception Mastery Self IV */
     , (4500014, 859, 2) /* Deception Mastery Other IV */
     , (4500014, 265, 2) /* Defenselessness Other IV */
     , (4500014, 5766, 2) /* Dirty Fighting Ineptitude Other IV */
     , (4500014, 5774, 2) /* Dirty Fighting Mastery Other IV */
     , (4500014, 5782, 2) /* Dirty Fighting Mastery Self IV */
     , (4500014, 5790, 2) /* Dual Wield Ineptitude Other IV */
     , (4500014, 5798, 2) /* Dual Wield Mastery Other IV */
     , (4500014, 5806, 2) /* Dual Wield Mastery Self IV */
     , (4500014, 967, 2) /* Faithlessness Other IV */
     , (4500014, 955, 2) /* Fealty Other IV */
     , (4500014, 949, 2) /* Fealty Self IV */
     , (4500014, 1466, 2) /* Feeblemind Other IV */
     , (4500014, 1748, 2) /* Fletching Ineptitude Other IV */
     , (4500014, 1736, 2) /* Fletching Mastery Other IV */
     , (4500014, 1742, 2) /* Fletching Mastery Self IV */
     , (4500014, 895, 2) /* Healing Ineptitude Other IV */
     , (4500014, 883, 2) /* Healing Mastery Other IV */
     , (4500014, 877, 2) /* Healing Mastery Self IV */
     , (4500014, 253, 2) /* Impregnability Other IV */
     , (4500014, 259, 2) /* Impregnability Self IV */
     , (4500014, 242, 2) /* Invulnerability Other IV */
     , (4500014, 247, 2) /* Invulnerability Self IV */
     , (4500014, 596, 2) /* Item Enchantment Ineptitude Other IV */
     , (4500014, 590, 2) /* Item Enchantment Mastery Other IV */
     , (4500014, 584, 2) /* Item Enchantment Mastery Self IV */
     , (4500014, 735, 2) /* Item Tinkering Expertise Other IV */
     , (4500014, 729, 2) /* Item Tinkering Expertise Self IV */
     , (4500014, 747, 2) /* Item Tinkering Ignorance Other IV */
     , (4500014, 1015, 2) /* Jumping Ineptitude Other IV */
     , (4500014, 973, 2) /* Jumping Mastery Self IV */
     , (4500014, 979, 2) /* Jumping Mastery Other IV */
     , (4500014, 1003, 2) /* Leaden Feet Other IV */
     , (4500014, 919, 2) /* Leadership Ineptitude Other IV */
     , (4500014, 907, 2) /* Leadership Mastery Other IV */
     , (4500014, 901, 2) /* Leadership Mastery Self IV */
     , (4500014, 626, 2) /* Life Magic Ineptitude Other IV */
     , (4500014, 614, 2) /* Life Magic Mastery Other IV */
     , (4500014, 608, 2) /* Life Magic Mastery Self IV */
     , (4500014, 943, 2) /* Lockpick Ineptitude Other IV */
     , (4500014, 931, 2) /* Lockpick Mastery Other IV */
     , (4500014, 925, 2) /* Lockpick Mastery Self IV */
     , (4500014, 759, 2) /* Magic Item Tinkering Expertise Other IV */
     , (4500014, 753, 2) /* Magic Item Tinkering Expertise Self IV */
     , (4500014, 771, 2) /* Magic Item Tinkering Ignorance Other IV */
     , (4500014, 271, 2) /* Magic Resistance Other IV */
     , (4500014, 277, 2) /* Magic Resistance Self IV */
     , (4500014, 283, 2) /* Magic Yield Other IV */
     , (4500014, 675, 2) /* Mana Conversion Ineptitude Other IV */
     , (4500014, 662, 2) /* Mana Conversion Mastery Other IV */
     , (4500014, 656, 2) /* Mana Conversion Mastery Self IV */
     , (4500014, 807, 2) /* Monster Attunement Other IV */
     , (4500014, 801, 2) /* Monster Attunement Self IV */
     , (4500014, 820, 2) /* Monster Unfamiliarity Other IV */
     , (4500014, 833, 2) /* Person Attunement Other IV */
     , (4500014, 827, 2) /* Person Attunement Self IV */
     , (4500014, 846, 2) /* Person Unfamiliarity Other IV */
     , (4500014, 5814, 2) /* Recklessness Ineptitude Other IV */
     , (4500014, 5830, 2) /* Recklessness Mastery Self IV */
     , (4500014, 5822, 2) /* Recklessness Mastery Other IV */
     , (4500014, 5838, 2) /* Shield Ineptitude Other IV */
     , (4500014, 5854, 2) /* Shield Mastery Self IV */
     , (4500014, 5846, 2) /* Shield Mastery Other IV */
     , (4500014, 5862, 2) /* Sneak Attack Ineptitude Other IV */
     , (4500014, 5870, 2) /* Sneak Attack Mastery Other IV */
     , (4500014, 5878, 2) /* Sneak Attack Mastery Self IV */
     , (4500014, 991, 2) /* Sprint Other IV */
     , (4500014, 985, 2) /* Sprint Self IV */
     , (4500014, 427, 2) /* Heavy Weapon Ineptitude Other IV */
     , (4500014, 421, 2) /* Heavy Weapon Mastery Self IV */
     , (4500014, 415, 2) /* Heavy Weapon Mastery Other IV */
     , (4500014, 5078, 2) /* Two Handed Combat Ineptitude Other IV */
     , (4500014, 5094, 2) /* Two Handed Combat Mastery Other IV */
     , (4500014, 5102, 2) /* Two Handed Combat Mastery Self IV */
     , (4500014, 5422, 2) /* Void Magic Ineptitude Other IV */
     , (4500014, 5406, 2) /* Void Magic Mastery Other IV */
     , (4500014, 5414, 2) /* Void Magic Mastery Self IV */
     , (4500014, 232, 2) /* Vulnerability Other IV */
     , (4500014, 650, 2) /* War Magic Ineptitude Other IV */
     , (4500014, 638, 2) /* War Magic Mastery Other IV */
     , (4500014, 632, 2) /* War Magic Mastery Self IV */
     , (4500014, 783, 2) /* Weapon Tinkering Expertise Other IV */
     , (4500014, 777, 2) /* Weapon Tinkering Expertise Self IV */
     , (4500014, 795, 2) /* Weapon Tinkering Ignorance Other IV */
     , (4500014, 1442, 2) /* Bafflement Other IV */
     , (4500014, 1394, 2) /* Clumsiness Other IV */
     , (4500014, 1382, 2) /* Coordination Other IV */
     , (4500014, 1376, 2) /* Coordination Self IV */
     , (4500014, 1358, 2) /* Endurance Other IV */
     , (4500014, 1352, 2) /* Endurance Self IV */
     , (4500014, 1430, 2) /* Focus Other IV */
     , (4500014, 1424, 2) /* Focus Self IV */
     , (4500014, 1370, 2) /* Frailty Other IV */
     , (4500014, 1406, 2) /* Quickness Other IV */
     , (4500014, 1400, 2) /* Quickness Self IV */
     , (4500014, 1418, 2) /* Slowness Other IV */
     , (4500014, 1335, 2) /* Strength Other IV */
     , (4500014, 1330, 2) /* Strength Self IV */
     , (4500014, 1341, 2) /* Weakness Other IV */
     , (4500014, 1454, 2) /* Willpower Other IV */
     , (4500014, 1448, 2) /* Willpower Self IV */
     , (4500014, 1906, 2) /* Devour Creature Magic Self */
     , (4500014, 1903, 2) /* Devour Creature Magic Other */
     , (4500014, 6111, 2) /* Summoning Mastery Other IV */
     , (4500014, 6119, 2) /* Summoning Mastery Self IV */
     , (4500014, 6132, 2) /* Summoning Ineptitude Other IV */;

DELETE FROM `weenie` WHERE `class_Id` = 4500015;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500015, 'lum4500015-lessoncreature5', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500015, 1, 8192) /* ItemType - Writable */
     , (4500015, 5, 0) /* EncumbranceVal */
     , (4500015, 16, 1) /* ItemUseable - No */
     , (4500015, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500015, 19, 750000) /* Value */
     , (4500015, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500015, 22, False) /* Inscribable */
     , (4500015, 51, True) /* VendorService */
     , (4500015, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500015, 1, 'Creature Magic V') /* Name */
     , (4500015, 16, 'Teaches the 133 Creature spells of level 5 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500015, 1, 0x02000155) /* Setup */
     , (4500015, 3, 0x20000014) /* SoundTable */
     , (4500015, 8, 0x0600336A) /* Icon */
     , (4500015, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500015, 50, 0x06006C38) /* IconOverlay - 5 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500015, 1773, 2) /* Alchemy Ineptitude Other V */
     , (4500015, 1761, 2) /* Alchemy Mastery Other V */
     , (4500015, 1767, 2) /* Alchemy Mastery Self V */
     , (4500015, 700, 2) /* Arcane Benightedness Other V */
     , (4500015, 688, 2) /* Arcane Enlightenment Other V */
     , (4500015, 682, 2) /* Arcane Enlightenment Self V */
     , (4500015, 3510, 2) /* Arcanum Enlightenment V */
     , (4500015, 3503, 2) /* Arcanum Salvaging Self V */
     , (4500015, 706, 2) /* Armor Tinkering Expertise Self V */
     , (4500015, 712, 2) /* Armor Tinkering Expertise Other V */
     , (4500015, 724, 2) /* Armor Tinkering Ignorance Other V */
     , (4500015, 308, 2) /* Light Weapon Ineptitude Other V */
     , (4500015, 302, 2) /* Light Weapon Mastery Self V */
     , (4500015, 296, 2) /* Light Weapon Mastery Other V */
     , (4500015, 477, 2) /* Missile Weapon Ineptitude Other V */
     , (4500015, 471, 2) /* Missile Weapon Mastery Self V */
     , (4500015, 465, 2) /* Missile Weapon Mastery Other V */
     , (4500015, 1725, 2) /* Cooking Ineptitude Other V */
     , (4500015, 1719, 2) /* Cooking Mastery Self V */
     , (4500015, 1713, 2) /* Cooking Mastery Other V */
     , (4500015, 573, 2) /* Creature Enchantment Ineptitude Other V */
     , (4500015, 567, 2) /* Creature Enchantment Mastery Other V */
     , (4500015, 561, 2) /* Creature Enchantment Mastery Self V */
     , (4500015, 332, 2) /* Finesse Weapon Ineptitude Other V */
     , (4500015, 326, 2) /* Finesse Weapon Mastery Self V */
     , (4500015, 320, 2) /* Finesse Weapon Mastery Other V */
     , (4500015, 872, 2) /* Deception Ineptitude Other V */
     , (4500015, 854, 2) /* Deception Mastery Self V */
     , (4500015, 860, 2) /* Deception Mastery Other V */
     , (4500015, 266, 2) /* Defenselessness Other V */
     , (4500015, 5767, 2) /* Dirty Fighting Ineptitude Other V */
     , (4500015, 5775, 2) /* Dirty Fighting Mastery Other V */
     , (4500015, 5783, 2) /* Dirty Fighting Mastery Self V */
     , (4500015, 5791, 2) /* Dual Wield Ineptitude Other V */
     , (4500015, 5799, 2) /* Dual Wield Mastery Other V */
     , (4500015, 5807, 2) /* Dual Wield Mastery Self V */
     , (4500015, 968, 2) /* Faithlessness Other V */
     , (4500015, 956, 2) /* Fealty Other V */
     , (4500015, 950, 2) /* Fealty Self V */
     , (4500015, 1467, 2) /* Feeblemind Other V */
     , (4500015, 1749, 2) /* Fletching Ineptitude Other V */
     , (4500015, 1737, 2) /* Fletching Mastery Other V */
     , (4500015, 1743, 2) /* Fletching Mastery Self V */
     , (4500015, 896, 2) /* Healing Ineptitude Other V */
     , (4500015, 884, 2) /* Healing Mastery Other V */
     , (4500015, 878, 2) /* Healing Mastery Self V */
     , (4500015, 254, 2) /* Impregnability Other V */
     , (4500015, 260, 2) /* Impregnability Self V */
     , (4500015, 243, 2) /* Invulnerability Other V */
     , (4500015, 248, 2) /* Invulnerability Self V */
     , (4500015, 597, 2) /* Item Enchantment Ineptitude Other V */
     , (4500015, 591, 2) /* Item Enchantment Mastery Other V */
     , (4500015, 585, 2) /* Item Enchantment Mastery Self V */
     , (4500015, 736, 2) /* Item Tinkering Expertise Other V */
     , (4500015, 730, 2) /* Item Tinkering Expertise Self V */
     , (4500015, 748, 2) /* Item Tinkering Ignorance Other V */
     , (4500015, 1016, 2) /* Jumping Ineptitude Other V */
     , (4500015, 974, 2) /* Jumping Mastery Self V */
     , (4500015, 980, 2) /* Jumping Mastery Other V */
     , (4500015, 1004, 2) /* Leaden Feet Other V */
     , (4500015, 920, 2) /* Leadership Ineptitude Other V */
     , (4500015, 908, 2) /* Leadership Mastery Other V */
     , (4500015, 902, 2) /* Leadership Mastery Self V */
     , (4500015, 627, 2) /* Life Magic Ineptitude Other V */
     , (4500015, 615, 2) /* Life Magic Mastery Other V */
     , (4500015, 609, 2) /* Life Magic Mastery Self V */
     , (4500015, 944, 2) /* Lockpick Ineptitude Other V */
     , (4500015, 932, 2) /* Lockpick Mastery Other V */
     , (4500015, 926, 2) /* Lockpick Mastery Self V */
     , (4500015, 760, 2) /* Magic Item Tinkering Expertise Other V */
     , (4500015, 754, 2) /* Magic Item Tinkering Expertise Self V */
     , (4500015, 772, 2) /* Magic Item Tinkering Ignorance Other V */
     , (4500015, 272, 2) /* Magic Resistance Other V */
     , (4500015, 278, 2) /* Magic Resistance Self V */
     , (4500015, 284, 2) /* Magic Yield Other V */
     , (4500015, 676, 2) /* Mana Conversion Ineptitude Other V */
     , (4500015, 663, 2) /* Mana Conversion Mastery Other V */
     , (4500015, 657, 2) /* Mana Conversion Mastery Self V */
     , (4500015, 808, 2) /* Monster Attunement Other V */
     , (4500015, 802, 2) /* Monster Attunement Self V */
     , (4500015, 821, 2) /* Monster Unfamiliarity Other V */
     , (4500015, 834, 2) /* Person Attunement Other V */
     , (4500015, 828, 2) /* Person Attunement Self V */
     , (4500015, 847, 2) /* Person Unfamiliarity Other V */
     , (4500015, 5815, 2) /* Recklessness Ineptitude Other V */
     , (4500015, 5831, 2) /* Recklessness Mastery Self V */
     , (4500015, 5823, 2) /* Recklessness Mastery Other V */
     , (4500015, 5839, 2) /* Shield Ineptitude Other V */
     , (4500015, 5855, 2) /* Shield Mastery Self V */
     , (4500015, 5847, 2) /* Shield Mastery Other V */
     , (4500015, 5863, 2) /* Sneak Attack Ineptitude Other V */
     , (4500015, 5871, 2) /* Sneak Attack Mastery Other V */
     , (4500015, 5879, 2) /* Sneak Attack Mastery Self V */
     , (4500015, 992, 2) /* Sprint Other V */
     , (4500015, 986, 2) /* Sprint Self V */
     , (4500015, 428, 2) /* Heavy Weapon Ineptitude Other V */
     , (4500015, 422, 2) /* Heavy Weapon Mastery Self V */
     , (4500015, 416, 2) /* Heavy Weapon Mastery Other V */
     , (4500015, 5079, 2) /* Two Handed Combat Ineptitude Other V */
     , (4500015, 5095, 2) /* Two Handed Combat Mastery Other V */
     , (4500015, 5103, 2) /* Two Handed Combat Mastery Self V */
     , (4500015, 5423, 2) /* Void Magic Ineptitude Other V */
     , (4500015, 5407, 2) /* Void Magic Mastery Other V */
     , (4500015, 5415, 2) /* Void Magic Mastery Self V */
     , (4500015, 233, 2) /* Vulnerability Other V */
     , (4500015, 651, 2) /* War Magic Ineptitude Other V */
     , (4500015, 639, 2) /* War Magic Mastery Other V */
     , (4500015, 633, 2) /* War Magic Mastery Self V */
     , (4500015, 784, 2) /* Weapon Tinkering Expertise Other V */
     , (4500015, 778, 2) /* Weapon Tinkering Expertise Self V */
     , (4500015, 796, 2) /* Weapon Tinkering Ignorance Other V */
     , (4500015, 1443, 2) /* Bafflement Other V */
     , (4500015, 1395, 2) /* Clumsiness Other V */
     , (4500015, 1383, 2) /* Coordination Other V */
     , (4500015, 1377, 2) /* Coordination Self V */
     , (4500015, 1359, 2) /* Endurance Other V */
     , (4500015, 1353, 2) /* Endurance Self V */
     , (4500015, 1431, 2) /* Focus Other V */
     , (4500015, 1425, 2) /* Focus Self V */
     , (4500015, 1371, 2) /* Frailty Other V */
     , (4500015, 1407, 2) /* Quickness Other V */
     , (4500015, 1401, 2) /* Quickness Self V */
     , (4500015, 1419, 2) /* Slowness Other V */
     , (4500015, 1336, 2) /* Strength Other V */
     , (4500015, 1331, 2) /* Strength Self V */
     , (4500015, 1342, 2) /* Weakness Other V */
     , (4500015, 1455, 2) /* Willpower Other V */
     , (4500015, 1449, 2) /* Willpower Self V */
     , (4500015, 1912, 2) /* Purge Creature Magic Self */
     , (4500015, 1909, 2) /* Purge Creature Magic Other */
     , (4500015, 6112, 2) /* Summoning Mastery Other V */
     , (4500015, 6120, 2) /* Summoning Mastery Self V */
     , (4500015, 6133, 2) /* Summoning Ineptitude Other V */;

DELETE FROM `weenie` WHERE `class_Id` = 4500016;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500016, 'lum4500016-lessoncreature6', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500016, 1, 8192) /* ItemType - Writable */
     , (4500016, 5, 0) /* EncumbranceVal */
     , (4500016, 16, 1) /* ItemUseable - No */
     , (4500016, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500016, 19, 5000000) /* Value */
     , (4500016, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500016, 22, False) /* Inscribable */
     , (4500016, 51, True) /* VendorService */
     , (4500016, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500016, 1, 'Creature Magic VI') /* Name */
     , (4500016, 16, 'Teaches the 133 Creature spells of level 6 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500016, 1, 0x02000155) /* Setup */
     , (4500016, 3, 0x20000014) /* SoundTable */
     , (4500016, 8, 0x0600336A) /* Icon */
     , (4500016, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500016, 50, 0x06006C39) /* IconOverlay - 6 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500016, 1774, 2) /* Alchemy Ineptitude Other VI */
     , (4500016, 1762, 2) /* Alchemy Mastery Other VI */
     , (4500016, 1768, 2) /* Alchemy Mastery Self VI */
     , (4500016, 701, 2) /* Arcane Benightedness Other VI */
     , (4500016, 689, 2) /* Arcane Enlightenment Other VI */
     , (4500016, 683, 2) /* Arcane Enlightenment Self VI */
     , (4500016, 3511, 2) /* Arcanum Enlightenment VI */
     , (4500016, 3504, 2) /* Arcanum Salvaging Self VI */
     , (4500016, 707, 2) /* Armor Tinkering Expertise Self VI */
     , (4500016, 713, 2) /* Armor Tinkering Expertise Other VI */
     , (4500016, 725, 2) /* Armor Tinkering Ignorance Other VI */
     , (4500016, 309, 2) /* Light Weapon Ineptitude Other VI */
     , (4500016, 303, 2) /* Light Weapon Mastery Self VI */
     , (4500016, 297, 2) /* Light Weapon Mastery Other VI */
     , (4500016, 478, 2) /* Missile Weapon Ineptitude Other VI */
     , (4500016, 472, 2) /* Missile Weapon Mastery Self VI */
     , (4500016, 466, 2) /* Missile Weapon Mastery Other VI */
     , (4500016, 1726, 2) /* Cooking Ineptitude Other VI */
     , (4500016, 1720, 2) /* Cooking Mastery Self VI */
     , (4500016, 1714, 2) /* Cooking Mastery Other VI */
     , (4500016, 574, 2) /* Creature Enchantment Ineptitude Other VI */
     , (4500016, 568, 2) /* Creature Enchantment Mastery Other VI */
     , (4500016, 562, 2) /* Creature Enchantment Mastery Self VI */
     , (4500016, 333, 2) /* Finesse Weapon Ineptitude Other VI */
     , (4500016, 327, 2) /* Finesse Weapon Mastery Self VI */
     , (4500016, 321, 2) /* Finesse Weapon Mastery Other VI */
     , (4500016, 873, 2) /* Deception Ineptitude Other VI */
     , (4500016, 855, 2) /* Deception Mastery Self VI */
     , (4500016, 861, 2) /* Deception Mastery Other VI */
     , (4500016, 267, 2) /* Defenselessness Other VI */
     , (4500016, 5768, 2) /* Dirty Fighting Ineptitude Other VI */
     , (4500016, 5776, 2) /* Dirty Fighting Mastery Other VI */
     , (4500016, 5784, 2) /* Dirty Fighting Mastery Self VI */
     , (4500016, 5792, 2) /* Dual Wield Ineptitude Other VI */
     , (4500016, 5800, 2) /* Dual Wield Mastery Other VI */
     , (4500016, 5808, 2) /* Dual Wield Mastery Self VI */
     , (4500016, 969, 2) /* Faithlessness Other VI */
     , (4500016, 957, 2) /* Fealty Other VI */
     , (4500016, 951, 2) /* Fealty Self VI */
     , (4500016, 1468, 2) /* Feeblemind Other VI */
     , (4500016, 1750, 2) /* Fletching Ineptitude Other VI */
     , (4500016, 1738, 2) /* Fletching Mastery Other VI */
     , (4500016, 1744, 2) /* Fletching Mastery Self VI */
     , (4500016, 897, 2) /* Healing Ineptitude Other VI */
     , (4500016, 885, 2) /* Healing Mastery Other VI */
     , (4500016, 879, 2) /* Healing Mastery Self VI */
     , (4500016, 255, 2) /* Impregnability Other VI */
     , (4500016, 261, 2) /* Impregnability Self VI */
     , (4500016, 244, 2) /* Invulnerability Other VI */
     , (4500016, 249, 2) /* Invulnerability Self VI */
     , (4500016, 598, 2) /* Item Enchantment Ineptitude Other VI */
     , (4500016, 592, 2) /* Item Enchantment Mastery Other VI */
     , (4500016, 586, 2) /* Item Enchantment Mastery Self VI */
     , (4500016, 737, 2) /* Item Tinkering Expertise Other VI */
     , (4500016, 731, 2) /* Item Tinkering Expertise Self VI */
     , (4500016, 749, 2) /* Item Tinkering Ignorance Other VI */
     , (4500016, 1017, 2) /* Jumping Ineptitude Other VI */
     , (4500016, 975, 2) /* Jumping Mastery Self VI */
     , (4500016, 981, 2) /* Jumping Mastery Other VI */
     , (4500016, 1005, 2) /* Leaden Feet Other VI */
     , (4500016, 921, 2) /* Leadership Ineptitude Other VI */
     , (4500016, 909, 2) /* Leadership Mastery Other VI */
     , (4500016, 903, 2) /* Leadership Mastery Self VI */
     , (4500016, 628, 2) /* Life Magic Ineptitude Other VI */
     , (4500016, 616, 2) /* Life Magic Mastery Other VI */
     , (4500016, 610, 2) /* Life Magic Mastery Self VI */
     , (4500016, 945, 2) /* Lockpick Ineptitude Other VI */
     , (4500016, 933, 2) /* Lockpick Mastery Other VI */
     , (4500016, 927, 2) /* Lockpick Mastery Self VI */
     , (4500016, 761, 2) /* Magic Item Tinkering Expertise Other VI */
     , (4500016, 755, 2) /* Magic Item Tinkering Expertise Self VI */
     , (4500016, 773, 2) /* Magic Item Tinkering Ignorance Other VI */
     , (4500016, 273, 2) /* Magic Resistance Other VI */
     , (4500016, 279, 2) /* Magic Resistance Self VI */
     , (4500016, 285, 2) /* Magic Yield Other VI */
     , (4500016, 677, 2) /* Mana Conversion Ineptitude Other VI */
     , (4500016, 664, 2) /* Mana Conversion Mastery Other VI */
     , (4500016, 658, 2) /* Mana Conversion Mastery Self VI */
     , (4500016, 809, 2) /* Monster Attunement Other VI */
     , (4500016, 803, 2) /* Monster Attunement Self VI */
     , (4500016, 822, 2) /* Monster Unfamiliarity Other VI */
     , (4500016, 835, 2) /* Person Attunement Other VI */
     , (4500016, 829, 2) /* Person Attunement Self VI */
     , (4500016, 848, 2) /* Person Unfamiliarity Other VI */
     , (4500016, 5816, 2) /* Recklessness Ineptitude Other VI */
     , (4500016, 5832, 2) /* Recklessness Mastery Self VI */
     , (4500016, 5824, 2) /* Recklessness Mastery Other VI */
     , (4500016, 5840, 2) /* Shield Ineptitude Other VI */
     , (4500016, 5856, 2) /* Shield Mastery Self VI */
     , (4500016, 5848, 2) /* Shield Mastery Other VI */
     , (4500016, 5864, 2) /* Sneak Attack Ineptitude Other VI */
     , (4500016, 5872, 2) /* Sneak Attack Mastery Other VI */
     , (4500016, 5880, 2) /* Sneak Attack Mastery Self VI */
     , (4500016, 993, 2) /* Sprint Other VI */
     , (4500016, 987, 2) /* Sprint Self VI */
     , (4500016, 429, 2) /* Heavy Weapon Ineptitude Other VI */
     , (4500016, 423, 2) /* Heavy Weapon Mastery Self VI */
     , (4500016, 417, 2) /* Heavy Weapon Mastery Other VI */
     , (4500016, 5080, 2) /* Two Handed Combat Ineptitude Other VI */
     , (4500016, 5096, 2) /* Two Handed Combat Mastery Other VI */
     , (4500016, 5104, 2) /* Two Handed Combat Mastery Self VI */
     , (4500016, 5424, 2) /* Void Magic Ineptitude Other VI */
     , (4500016, 5408, 2) /* Void Magic Mastery Other VI */
     , (4500016, 5416, 2) /* Void Magic Mastery Self VI */
     , (4500016, 234, 2) /* Vulnerability Other VI */
     , (4500016, 652, 2) /* War Magic Ineptitude Other VI */
     , (4500016, 640, 2) /* War Magic Mastery Other VI */
     , (4500016, 634, 2) /* War Magic Mastery Self VI */
     , (4500016, 785, 2) /* Weapon Tinkering Expertise Other VI */
     , (4500016, 779, 2) /* Weapon Tinkering Expertise Self VI */
     , (4500016, 797, 2) /* Weapon Tinkering Ignorance Other VI */
     , (4500016, 1444, 2) /* Bafflement Other VI */
     , (4500016, 1396, 2) /* Clumsiness Other VI */
     , (4500016, 1384, 2) /* Coordination Other VI */
     , (4500016, 1378, 2) /* Coordination Self VI */
     , (4500016, 1360, 2) /* Endurance Other VI */
     , (4500016, 1354, 2) /* Endurance Self VI */
     , (4500016, 1432, 2) /* Focus Other VI */
     , (4500016, 1426, 2) /* Focus Self VI */
     , (4500016, 1372, 2) /* Frailty Other VI */
     , (4500016, 1408, 2) /* Quickness Other VI */
     , (4500016, 1402, 2) /* Quickness Self VI */
     , (4500016, 1420, 2) /* Slowness Other VI */
     , (4500016, 1337, 2) /* Strength Other VI */
     , (4500016, 1332, 2) /* Strength Self VI */
     , (4500016, 1343, 2) /* Weakness Other VI */
     , (4500016, 1456, 2) /* Willpower Other VI */
     , (4500016, 1450, 2) /* Willpower Self VI */
     , (4500016, 1918, 2) /* Nullify Creature Magic Self */
     , (4500016, 1915, 2) /* Nullify Creature Magic Other */
     , (4500016, 6113, 2) /* Summoning Mastery Other VI */
     , (4500016, 6121, 2) /* Summoning Mastery Self VI */
     , (4500016, 6134, 2) /* Summoning Ineptitude Other VI */;

DELETE FROM `weenie` WHERE `class_Id` = 4500017;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500017, 'lum4500017-lessoncreature7', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500017, 1, 8192) /* ItemType - Writable */
     , (4500017, 5, 0) /* EncumbranceVal */
     , (4500017, 16, 1) /* ItemUseable - No */
     , (4500017, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500017, 19, 10000000) /* Value */
     , (4500017, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500017, 22, False) /* Inscribable */
     , (4500017, 51, True) /* VendorService */
     , (4500017, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500017, 1, 'Creature Magic VII') /* Name */
     , (4500017, 16, 'Teaches the 133 Creature spells of level 7 as soon as you buy it. You need no skill in Creature Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500017, 1, 0x02000155) /* Setup */
     , (4500017, 3, 0x20000014) /* SoundTable */
     , (4500017, 8, 0x0600336A) /* Icon */
     , (4500017, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500017, 50, 0x06006C3A) /* IconOverlay - 7 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500017, 2188, 2) /* Bottle Breaker */
     , (4500017, 2190, 2) /* Silencia's Boon */
     , (4500017, 2191, 2) /* Silencia's Blessing */
     , (4500017, 2192, 2) /* Hands of Chorizite */
     , (4500017, 2194, 2) /* Aliester's Boon */
     , (4500017, 2195, 2) /* Aliester's Blessing */
     , (4500017, 3512, 2) /* Arcanum Enlightenment VII */
     , (4500017, 2197, 2) /* Jibril's Blessing */
     , (4500017, 2196, 2) /* Jibril's Boon */
     , (4500017, 3505, 2) /* Arcanum Salvaging VII */
     , (4500017, 2198, 2) /* Jibril's Vitae */
     , (4500017, 2200, 2) /* Light Weapon Ineptitude Other VII */
     , (4500017, 2203, 2) /* Light Weapon Mastery Self VII */
     , (4500017, 2202, 2) /* Light Weapon Mastery Other VII */
     , (4500017, 2204, 2) /* Missile Weapon Ineptitude Other VII */
     , (4500017, 2207, 2) /* Missile Weapon Mastery Self VII */
     , (4500017, 2206, 2) /* Missile Weapon Mastery Other VII */
     , (4500017, 2208, 2) /* Challenger's Legacy */
     , (4500017, 2211, 2) /* Morimoto's Blessing */
     , (4500017, 2210, 2) /* Morimoto's Boon */
     , (4500017, 2212, 2) /* Wrath of Adja */
     , (4500017, 2214, 2) /* Adja's Boon */
     , (4500017, 2215, 2) /* Adja's Blessing */
     , (4500017, 2220, 2) /* Finesse Weapon Ineptitude Other VII */
     , (4500017, 2223, 2) /* Finesse Weapon Mastery Self VII */
     , (4500017, 2222, 2) /* Finesse Weapon Mastery Other VII */
     , (4500017, 2224, 2) /* Hearts on Sleeves */
     , (4500017, 2227, 2) /* Ketnan's Blessing */
     , (4500017, 2226, 2) /* Ketnan's Boon */
     , (4500017, 2228, 2) /* Broadside of a Barn */
     , (4500017, 5769, 2) /* Dirty Fighting Ineptitude Other VII */
     , (4500017, 5777, 2) /* Dirty Fighting Mastery Other VII */
     , (4500017, 5785, 2) /* Dirty Fighting Mastery Self VII */
     , (4500017, 5793, 2) /* Dual Wield Ineptitude Other VII */
     , (4500017, 5801, 2) /* Dual Wield Mastery Other VII */
     , (4500017, 5809, 2) /* Dual Wield Mastery Self VII */
     , (4500017, 2230, 2) /* Sashi Mu's Kiss */
     , (4500017, 2232, 2) /* Odif's Boon */
     , (4500017, 2233, 2) /* Odif's Blessing */
     , (4500017, 2064, 2) /* Self Loathing */
     , (4500017, 2234, 2) /* Twisted Digits */
     , (4500017, 2236, 2) /* Lilitha's Boon */
     , (4500017, 2237, 2) /* Lilitha's Blessing */
     , (4500017, 2238, 2) /* Unsteady Hands */
     , (4500017, 2240, 2) /* Avalenne's Boon */
     , (4500017, 2241, 2) /* Avalenne's Blessing */
     , (4500017, 2242, 2) /* Web of Deflection */
     , (4500017, 2243, 2) /* Aura of Deflection */
     , (4500017, 2244, 2) /* Web of Defense */
     , (4500017, 2245, 2) /* Aura of Defense */
     , (4500017, 2246, 2) /* Wrath of Celcynd */
     , (4500017, 2248, 2) /* Celcynd's Boon */
     , (4500017, 2249, 2) /* Celcynd's Blessing */
     , (4500017, 2250, 2) /* Yoshi's Boon */
     , (4500017, 2251, 2) /* Yoshi's Blessing */
     , (4500017, 2252, 2) /* Unfortunate Appraisal */
     , (4500017, 2254, 2) /* Feat of Radaz */
     , (4500017, 2257, 2) /* Jahannan's Blessing */
     , (4500017, 2256, 2) /* Jahannan's Boon */
     , (4500017, 2258, 2) /* Gears Unwound */
     , (4500017, 2260, 2) /* Kwipetian Vision */
     , (4500017, 2262, 2) /* Ar-Pei's Boon */
     , (4500017, 2263, 2) /* Ar-Pei's Blessing */
     , (4500017, 2264, 2) /* Wrath of Harlune */
     , (4500017, 2266, 2) /* Harlune's Boon */
     , (4500017, 2267, 2) /* Harlune's Blessing */
     , (4500017, 2268, 2) /* Fat Fingers */
     , (4500017, 2270, 2) /* Oswald's Boon */
     , (4500017, 2271, 2) /* Oswald's Blessing */
     , (4500017, 2276, 2) /* Celdiseth's Boon */
     , (4500017, 2277, 2) /* Celdiseth's Blessing */
     , (4500017, 2278, 2) /* Eyes Clouded */
     , (4500017, 2280, 2) /* Web of Resistance */
     , (4500017, 2281, 2) /* Aura of Resistance */
     , (4500017, 2282, 2) /* Futility */
     , (4500017, 2284, 2) /* Inefficient Investment */
     , (4500017, 2286, 2) /* Nuhmudira's Boon */
     , (4500017, 2287, 2) /* Nuhmudira's Blessing */
     , (4500017, 2288, 2) /* Topheron's Boon */
     , (4500017, 2289, 2) /* Topheron's Blessing */
     , (4500017, 2290, 2) /* Ignorance's Bliss */
     , (4500017, 2292, 2) /* Kaluhc's Boon */
     , (4500017, 2293, 2) /* Kaluhc's Blessing */
     , (4500017, 2294, 2) /* Introversion */
     , (4500017, 5817, 2) /* Recklessness Ineptitude Other VII */
     , (4500017, 5833, 2) /* Recklessness Mastery Self VII */
     , (4500017, 5825, 2) /* Recklessness Mastery Other VII */
     , (4500017, 5841, 2) /* Shield Ineptitude Other VII */
     , (4500017, 5857, 2) /* Shield Mastery Self VII */
     , (4500017, 5849, 2) /* Shield Mastery Other VII */
     , (4500017, 5865, 2) /* Sneak Attack Ineptitude Other VII */
     , (4500017, 5873, 2) /* Sneak Attack Mastery Other VII */
     , (4500017, 5881, 2) /* Sneak Attack Mastery Self VII */
     , (4500017, 2300, 2) /* Saladur's Boon */
     , (4500017, 2301, 2) /* Saladur's Blessing */
     , (4500017, 2306, 2) /* Heavy Weapon Ineptitude Other VII */
     , (4500017, 2309, 2) /* Heavy Weapon Mastery Self VII */
     , (4500017, 2308, 2) /* Heavy Weapon Mastery Other VII */
     , (4500017, 5081, 2) /* Greased Palms */
     , (4500017, 5097, 2) /* Boon of T'ing */
     , (4500017, 5105, 2) /* Blessing of T'ing */
     , (4500017, 5425, 2) /* Void Magic Ineptitude Other VII */
     , (4500017, 5409, 2) /* Void Magic Mastery Other VII */
     , (4500017, 5417, 2) /* Void Magic Mastery Self VII */
     , (4500017, 2318, 2) /* Gravity Well */
     , (4500017, 2320, 2) /* Wrath of the Hieromancer */
     , (4500017, 2322, 2) /* Hieromancer's Boon */
     , (4500017, 2323, 2) /* Hieromancer's Blessing */
     , (4500017, 2324, 2) /* Koga's Boon */
     , (4500017, 2325, 2) /* Koga's Blessing */
     , (4500017, 2326, 2) /* Eye of the Grunt */
     , (4500017, 2054, 2) /* Synaptic Misfire */
     , (4500017, 2056, 2) /* Ataxia */
     , (4500017, 2058, 2) /* Boon of Refinement */
     , (4500017, 2059, 2) /* Honed Control */
     , (4500017, 2060, 2) /* Temeritous Touch */
     , (4500017, 2061, 2) /* Perseverance */
     , (4500017, 2066, 2) /* Calming Gaze */
     , (4500017, 2067, 2) /* Inner Calm */
     , (4500017, 2068, 2) /* Brittle Bones */
     , (4500017, 2080, 2) /* Ogfoot */
     , (4500017, 2081, 2) /* Hastening */
     , (4500017, 2084, 2) /* Belly of Lead */
     , (4500017, 2086, 2) /* Might of the 5 Mules */
     , (4500017, 2087, 2) /* Might of the Lugians */
     , (4500017, 2088, 2) /* Senescence */
     , (4500017, 2090, 2) /* Bolstered Will */
     , (4500017, 2091, 2) /* Mind Blossom */
     , (4500017, 3185, 2) /* Eradicate Creature Magic Self */
     , (4500017, 3184, 2) /* Eradicate Creature Magic Other */
     , (4500017, 6114, 2) /* Summoning Mastery Other VII */
     , (4500017, 6122, 2) /* Summoning Mastery Self VII */
     , (4500017, 6135, 2) /* Summoning Ineptitude Other VII */;
