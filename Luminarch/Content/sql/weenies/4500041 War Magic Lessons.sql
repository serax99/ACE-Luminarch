-- Luminarch: lessons. What the Professor of War Magic (53381) teaches, one lesson for each level of spells. See Luminarch/LESSONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500041;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500041, 'lum4500041-lessonwar1', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500041, 1, 8192) /* ItemType - Writable */
     , (4500041, 5, 0) /* EncumbranceVal */
     , (4500041, 16, 1) /* ItemUseable - No */
     , (4500041, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500041, 19, 2000) /* Value */
     , (4500041, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500041, 22, False) /* Inscribable */
     , (4500041, 51, True) /* VendorService */
     , (4500041, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500041, 1, 'War Magic I') /* Name */
     , (4500041, 16, 'Teaches the 21 War spells of level 1 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500041, 1, 0x02000155) /* Setup */
     , (4500041, 3, 0x20000014) /* SoundTable */
     , (4500041, 8, 0x0600359E) /* Icon */
     , (4500041, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500041, 50, 0x06006C34) /* IconOverlay - 1 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500041, 2711, 2) /* Acid Arc I */
     , (4500041, 2753, 2) /* Blade Arc I */
     , (4500041, 2739, 2) /* Flame Arc I */
     , (4500041, 2718, 2) /* Force Arc I */
     , (4500041, 2725, 2) /* Frost Arc I */
     , (4500041, 2732, 2) /* Lightning Arc I */
     , (4500041, 2746, 2) /* Shock Arc I */
     , (4500041, 1790, 2) /* Acid Streak I */
     , (4500041, 58, 2) /* Acid Stream I */
     , (4500041, 27, 2) /* Flame Bolt I */
     , (4500041, 1796, 2) /* Flame Streak I */
     , (4500041, 86, 2) /* Force Bolt I */
     , (4500041, 1802, 2) /* Force Streak I */
     , (4500041, 28, 2) /* Frost Bolt I */
     , (4500041, 1808, 2) /* Frost Streak I */
     , (4500041, 75, 2) /* Lightning Bolt I */
     , (4500041, 1814, 2) /* Lightning Streak I */
     , (4500041, 64, 2) /* Shock Wave I */
     , (4500041, 1820, 2) /* Shock Wave Streak I */
     , (4500041, 92, 2) /* Whirling Blade I */
     , (4500041, 1826, 2) /* Whirling Blade Streak I */;

DELETE FROM `weenie` WHERE `class_Id` = 4500042;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500042, 'lum4500042-lessonwar2', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500042, 1, 8192) /* ItemType - Writable */
     , (4500042, 5, 0) /* EncumbranceVal */
     , (4500042, 16, 1) /* ItemUseable - No */
     , (4500042, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500042, 19, 5000) /* Value */
     , (4500042, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500042, 22, False) /* Inscribable */
     , (4500042, 51, True) /* VendorService */
     , (4500042, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500042, 1, 'War Magic II') /* Name */
     , (4500042, 16, 'Teaches the 21 War spells of level 2 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500042, 1, 0x02000155) /* Setup */
     , (4500042, 3, 0x20000014) /* SoundTable */
     , (4500042, 8, 0x0600359E) /* Icon */
     , (4500042, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500042, 50, 0x06006C35) /* IconOverlay - 2 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500042, 2712, 2) /* Acid Arc II */
     , (4500042, 2754, 2) /* Blade Arc II */
     , (4500042, 2740, 2) /* Flame Arc II */
     , (4500042, 2719, 2) /* Force Arc II */
     , (4500042, 2726, 2) /* Frost Arc II */
     , (4500042, 2733, 2) /* Lightning Arc II */
     , (4500042, 2747, 2) /* Shock Arc II */
     , (4500042, 1791, 2) /* Acid Streak II */
     , (4500042, 59, 2) /* Acid Stream II */
     , (4500042, 81, 2) /* Flame Bolt II */
     , (4500042, 1797, 2) /* Flame Streak II */
     , (4500042, 87, 2) /* Force Bolt II */
     , (4500042, 1803, 2) /* Force Streak II */
     , (4500042, 70, 2) /* Frost Bolt II */
     , (4500042, 1809, 2) /* Frost Streak II */
     , (4500042, 76, 2) /* Lightning Bolt II */
     , (4500042, 1815, 2) /* Lightning Streak II */
     , (4500042, 65, 2) /* Shock Wave II */
     , (4500042, 1821, 2) /* Shock Wave Streak II */
     , (4500042, 93, 2) /* Whirling Blade II */
     , (4500042, 1827, 2) /* Whirling Blade Streak II */;

DELETE FROM `weenie` WHERE `class_Id` = 4500043;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500043, 'lum4500043-lessonwar3', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500043, 1, 8192) /* ItemType - Writable */
     , (4500043, 5, 0) /* EncumbranceVal */
     , (4500043, 16, 1) /* ItemUseable - No */
     , (4500043, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500043, 19, 40000) /* Value */
     , (4500043, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500043, 22, False) /* Inscribable */
     , (4500043, 51, True) /* VendorService */
     , (4500043, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500043, 1, 'War Magic III') /* Name */
     , (4500043, 16, 'Teaches the 35 War spells of level 3 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500043, 1, 0x02000155) /* Setup */
     , (4500043, 3, 0x20000014) /* SoundTable */
     , (4500043, 8, 0x0600359E) /* Icon */
     , (4500043, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500043, 50, 0x06006C36) /* IconOverlay - 3 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500043, 2713, 2) /* Acid Arc III */
     , (4500043, 2755, 2) /* Blade Arc III */
     , (4500043, 2741, 2) /* Flame Arc III */
     , (4500043, 2720, 2) /* Force Arc III */
     , (4500043, 2727, 2) /* Frost Arc III */
     , (4500043, 2734, 2) /* Lightning Arc III */
     , (4500043, 2748, 2) /* Shock Arc III */
     , (4500043, 1792, 2) /* Acid Streak III */
     , (4500043, 60, 2) /* Acid Stream III */
     , (4500043, 82, 2) /* Flame Bolt III */
     , (4500043, 1798, 2) /* Flame Streak III */
     , (4500043, 88, 2) /* Force Bolt III */
     , (4500043, 1804, 2) /* Force Streak III */
     , (4500043, 71, 2) /* Frost Bolt III */
     , (4500043, 1810, 2) /* Frost Streak III */
     , (4500043, 77, 2) /* Lightning Bolt III */
     , (4500043, 1816, 2) /* Lightning Streak III */
     , (4500043, 66, 2) /* Shock Wave III */
     , (4500043, 1822, 2) /* Shock Wave Streak III */
     , (4500043, 94, 2) /* Whirling Blade III */
     , (4500043, 1828, 2) /* Whirling Blade Streak III */
     , (4500043, 99, 2) /* Acid Blast III */
     , (4500043, 127, 2) /* Acid Volley III */
     , (4500043, 123, 2) /* Blade Blast III */
     , (4500043, 151, 2) /* Blade Volley III */
     , (4500043, 131, 2) /* Bludgeoning Volley III */
     , (4500043, 115, 2) /* Flame Blast III */
     , (4500043, 143, 2) /* Flame Volley III */
     , (4500043, 119, 2) /* Force Blast III */
     , (4500043, 147, 2) /* Force Volley III */
     , (4500043, 107, 2) /* Frost Blast III */
     , (4500043, 135, 2) /* Frost Volley III */
     , (4500043, 111, 2) /* Lightning Blast III */
     , (4500043, 139, 2) /* Lightning Volley III */
     , (4500043, 103, 2) /* Shock Blast III */;

DELETE FROM `weenie` WHERE `class_Id` = 4500044;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500044, 'lum4500044-lessonwar4', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500044, 1, 8192) /* ItemType - Writable */
     , (4500044, 5, 0) /* EncumbranceVal */
     , (4500044, 16, 1) /* ItemUseable - No */
     , (4500044, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500044, 19, 200000) /* Value */
     , (4500044, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500044, 22, False) /* Inscribable */
     , (4500044, 51, True) /* VendorService */
     , (4500044, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500044, 1, 'War Magic IV') /* Name */
     , (4500044, 16, 'Teaches the 35 War spells of level 4 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500044, 1, 0x02000155) /* Setup */
     , (4500044, 3, 0x20000014) /* SoundTable */
     , (4500044, 8, 0x0600359E) /* Icon */
     , (4500044, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500044, 50, 0x06006C37) /* IconOverlay - 4 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500044, 2714, 2) /* Acid Arc IV */
     , (4500044, 2756, 2) /* Blade Arc IV */
     , (4500044, 2742, 2) /* Flame Arc IV */
     , (4500044, 2721, 2) /* Force Arc IV */
     , (4500044, 2728, 2) /* Frost Arc IV */
     , (4500044, 2735, 2) /* Lightning Arc IV */
     , (4500044, 2749, 2) /* Shock Arc IV */
     , (4500044, 1793, 2) /* Acid Streak IV */
     , (4500044, 61, 2) /* Acid Stream IV */
     , (4500044, 83, 2) /* Flame Bolt IV */
     , (4500044, 1799, 2) /* Flame Streak IV */
     , (4500044, 89, 2) /* Force Bolt IV */
     , (4500044, 1805, 2) /* Force Streak IV */
     , (4500044, 72, 2) /* Frost Bolt IV */
     , (4500044, 1811, 2) /* Frost Streak IV */
     , (4500044, 78, 2) /* Lightning Bolt IV */
     , (4500044, 1817, 2) /* Lightning Streak IV */
     , (4500044, 67, 2) /* Shock Wave IV */
     , (4500044, 1823, 2) /* Shock Wave Streak IV */
     , (4500044, 95, 2) /* Whirling Blade IV */
     , (4500044, 1829, 2) /* Whirling Blade Streak IV */
     , (4500044, 100, 2) /* Acid Blast IV */
     , (4500044, 128, 2) /* Acid Volley IV */
     , (4500044, 124, 2) /* Blade Blast IV */
     , (4500044, 152, 2) /* Blade Volley IV */
     , (4500044, 132, 2) /* Bludgeoning Volley IV */
     , (4500044, 116, 2) /* Flame Blast IV */
     , (4500044, 144, 2) /* Flame Volley IV */
     , (4500044, 120, 2) /* Force Blast IV */
     , (4500044, 148, 2) /* Force Volley IV */
     , (4500044, 108, 2) /* Frost Blast IV */
     , (4500044, 136, 2) /* Frost Volley IV */
     , (4500044, 112, 2) /* Lightning Blast IV */
     , (4500044, 140, 2) /* Lightning Volley IV */
     , (4500044, 104, 2) /* Shock Blast IV */;

DELETE FROM `weenie` WHERE `class_Id` = 4500045;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500045, 'lum4500045-lessonwar5', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500045, 1, 8192) /* ItemType - Writable */
     , (4500045, 5, 0) /* EncumbranceVal */
     , (4500045, 16, 1) /* ItemUseable - No */
     , (4500045, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500045, 19, 400000) /* Value */
     , (4500045, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500045, 22, False) /* Inscribable */
     , (4500045, 51, True) /* VendorService */
     , (4500045, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500045, 1, 'War Magic V') /* Name */
     , (4500045, 16, 'Teaches the 35 War spells of level 5 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500045, 1, 0x02000155) /* Setup */
     , (4500045, 3, 0x20000014) /* SoundTable */
     , (4500045, 8, 0x0600359E) /* Icon */
     , (4500045, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500045, 50, 0x06006C38) /* IconOverlay - 5 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500045, 2715, 2) /* Acid Arc V */
     , (4500045, 2757, 2) /* Blade Arc V */
     , (4500045, 2743, 2) /* Flame Arc V */
     , (4500045, 2722, 2) /* Force Arc V */
     , (4500045, 2729, 2) /* Frost Arc V */
     , (4500045, 2736, 2) /* Lightning Arc V */
     , (4500045, 2750, 2) /* Shock Arc V */
     , (4500045, 1794, 2) /* Acid Streak V */
     , (4500045, 62, 2) /* Acid Stream V */
     , (4500045, 84, 2) /* Flame Bolt V */
     , (4500045, 1800, 2) /* Flame Streak V */
     , (4500045, 90, 2) /* Force Bolt V */
     , (4500045, 1806, 2) /* Force Streak V */
     , (4500045, 73, 2) /* Frost Bolt V */
     , (4500045, 1812, 2) /* Frost Streak V */
     , (4500045, 79, 2) /* Lightning Bolt V */
     , (4500045, 1818, 2) /* Lightning Streak V */
     , (4500045, 68, 2) /* Shock Wave V */
     , (4500045, 1824, 2) /* Shock Wave Streak V */
     , (4500045, 96, 2) /* Whirling Blade V */
     , (4500045, 1830, 2) /* Whirling Blade Streak V */
     , (4500045, 101, 2) /* Acid Blast V */
     , (4500045, 129, 2) /* Acid Volley V */
     , (4500045, 125, 2) /* Blade Blast V */
     , (4500045, 153, 2) /* Blade Volley V */
     , (4500045, 133, 2) /* Bludgeoning Volley V */
     , (4500045, 117, 2) /* Flame Blast V */
     , (4500045, 145, 2) /* Flame Volley V */
     , (4500045, 121, 2) /* Force Blast V */
     , (4500045, 149, 2) /* Force Volley V */
     , (4500045, 109, 2) /* Frost Blast V */
     , (4500045, 137, 2) /* Frost Volley V */
     , (4500045, 113, 2) /* Lightning Blast V */
     , (4500045, 141, 2) /* Lightning Volley V */
     , (4500045, 105, 2) /* Shock Blast V */;

DELETE FROM `weenie` WHERE `class_Id` = 4500046;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500046, 'lum4500046-lessonwar6', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500046, 1, 8192) /* ItemType - Writable */
     , (4500046, 5, 0) /* EncumbranceVal */
     , (4500046, 16, 1) /* ItemUseable - No */
     , (4500046, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500046, 19, 2000000) /* Value */
     , (4500046, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500046, 22, False) /* Inscribable */
     , (4500046, 51, True) /* VendorService */
     , (4500046, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500046, 1, 'War Magic VI') /* Name */
     , (4500046, 16, 'Teaches the 35 War spells of level 6 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500046, 1, 0x02000155) /* Setup */
     , (4500046, 3, 0x20000014) /* SoundTable */
     , (4500046, 8, 0x0600359E) /* Icon */
     , (4500046, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500046, 50, 0x06006C39) /* IconOverlay - 6 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500046, 2716, 2) /* Acid Arc VI */
     , (4500046, 2758, 2) /* Blade Arc VI */
     , (4500046, 2744, 2) /* Flame Arc VI */
     , (4500046, 2723, 2) /* Force Arc VI */
     , (4500046, 2730, 2) /* Frost Arc VI */
     , (4500046, 2737, 2) /* Lightning Arc VI */
     , (4500046, 2751, 2) /* Shock Arc VI */
     , (4500046, 1795, 2) /* Acid Streak VI */
     , (4500046, 63, 2) /* Acid Stream VI */
     , (4500046, 85, 2) /* Flame Bolt VI */
     , (4500046, 1801, 2) /* Flame Streak VI */
     , (4500046, 91, 2) /* Force Bolt VI */
     , (4500046, 1807, 2) /* Force Streak VI */
     , (4500046, 74, 2) /* Frost Bolt VI */
     , (4500046, 1813, 2) /* Frost Streak VI */
     , (4500046, 80, 2) /* Lightning Bolt VI */
     , (4500046, 1819, 2) /* Lightning Streak VI */
     , (4500046, 69, 2) /* Shock Wave VI */
     , (4500046, 1825, 2) /* Shock Wave Streak VI */
     , (4500046, 97, 2) /* Whirling Blade VI */
     , (4500046, 1831, 2) /* Whirling Blade Streak VI */
     , (4500046, 102, 2) /* Acid Blast VI */
     , (4500046, 130, 2) /* Acid Volley VI */
     , (4500046, 126, 2) /* Blade Blast VI */
     , (4500046, 154, 2) /* Blade Volley VI */
     , (4500046, 134, 2) /* Bludgeoning Volley VI */
     , (4500046, 118, 2) /* Flame Blast VI */
     , (4500046, 146, 2) /* Flame Volley VI */
     , (4500046, 122, 2) /* Force Blast VI */
     , (4500046, 150, 2) /* Force Volley VI */
     , (4500046, 110, 2) /* Frost Blast VI */
     , (4500046, 138, 2) /* Frost Volley VI */
     , (4500046, 114, 2) /* Lightning Blast VI */
     , (4500046, 142, 2) /* Lightning Volley VI */
     , (4500046, 106, 2) /* Shock Blast VI */;

DELETE FROM `weenie` WHERE `class_Id` = 4500047;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500047, 'lum4500047-lessonwar7', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500047, 1, 8192) /* ItemType - Writable */
     , (4500047, 5, 0) /* EncumbranceVal */
     , (4500047, 16, 1) /* ItemUseable - No */
     , (4500047, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500047, 19, 4000000) /* Value */
     , (4500047, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500047, 22, False) /* Inscribable */
     , (4500047, 51, True) /* VendorService */
     , (4500047, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500047, 1, 'War Magic VII') /* Name */
     , (4500047, 16, 'Teaches the 35 War spells of level 7 as soon as you buy it. You need no skill in War Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500047, 1, 0x02000155) /* Setup */
     , (4500047, 3, 0x20000014) /* SoundTable */
     , (4500047, 8, 0x0600359E) /* Icon */
     , (4500047, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500047, 50, 0x06006C3A) /* IconOverlay - 7 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500047, 2717, 2) /* Acid Arc VII */
     , (4500047, 2759, 2) /* Blade Arc VII */
     , (4500047, 2745, 2) /* Flame Arc VII */
     , (4500047, 2724, 2) /* Force Arc VII */
     , (4500047, 2731, 2) /* Frost Arc VII */
     , (4500047, 2738, 2) /* Lightning Arc VII */
     , (4500047, 2752, 2) /* Shock Arc VII */
     , (4500047, 2121, 2) /* Corrosive Flash */
     , (4500047, 2122, 2) /* Disintegration */
     , (4500047, 2128, 2) /* Ilservian's Flame */
     , (4500047, 2129, 2) /* Sizzling Fury */
     , (4500047, 2132, 2) /* The Spike */
     , (4500047, 2133, 2) /* Outlander's Insolence */
     , (4500047, 2136, 2) /* Icy Torment */
     , (4500047, 2137, 2) /* Sudden Frost */
     , (4500047, 2140, 2) /* Alset's Coil */
     , (4500047, 2141, 2) /* Lhen's Flare */
     , (4500047, 2144, 2) /* Crushing Shame */
     , (4500047, 2145, 2) /* Cameron's Curse */
     , (4500047, 2146, 2) /* Evisceration */
     , (4500047, 2147, 2) /* Rending Wind */
     , (4500047, 2120, 2) /* Dissolving Vortex */
     , (4500047, 2123, 2) /* Celdiseth's Searing */
     , (4500047, 2124, 2) /* Sau Kolin's Sword */
     , (4500047, 2125, 2) /* Flensing Wings */
     , (4500047, 2126, 2) /* Thousand Fists */
     , (4500047, 2127, 2) /* Silencia's Scorn */
     , (4500047, 2130, 2) /* Infernae */
     , (4500047, 2131, 2) /* Stinging Needles */
     , (4500047, 2134, 2) /* Fusillade */
     , (4500047, 2135, 2) /* Winter's Embrace */
     , (4500047, 2138, 2) /* Blizzard */
     , (4500047, 2139, 2) /* Luminous Wrath */
     , (4500047, 2142, 2) /* Tempest */
     , (4500047, 2143, 2) /* Pummeling Storm */;
