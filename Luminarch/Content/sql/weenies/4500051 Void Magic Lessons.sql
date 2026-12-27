-- Luminarch: lessons. What the Professor of Void Magic (53385) teaches, one lesson for each level of spells. See Luminarch/LESSONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500051;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500051, 'lum4500051-lessonvoid1', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500051, 1, 8192) /* ItemType - Writable */
     , (4500051, 5, 0) /* EncumbranceVal */
     , (4500051, 16, 1) /* ItemUseable - No */
     , (4500051, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500051, 19, 1000) /* Value */
     , (4500051, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500051, 22, False) /* Inscribable */
     , (4500051, 51, True) /* VendorService */
     , (4500051, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500051, 1, 'Void Magic I') /* Name */
     , (4500051, 16, 'Teaches the 8 Void spells of level 1 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500051, 1, 0x02000155) /* Setup */
     , (4500051, 3, 0x20000014) /* SoundTable */
     , (4500051, 8, 0x06006E71) /* Icon */
     , (4500051, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500051, 50, 0x06006C34) /* IconOverlay - 1 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500051, 5387, 2) /* Corrosion I */
     , (4500051, 5395, 2) /* Corruption I */
     , (4500051, 5349, 2) /* Nether Bolt I */
     , (4500051, 5339, 2) /* Destructive Curse I */
     , (4500051, 5357, 2) /* Nether Streak I */
     , (4500051, 5371, 2) /* Festering Curse I */
     , (4500051, 5379, 2) /* Weakening Curse I */
     , (4500051, 5369, 2) /* Nether Arc I */;

DELETE FROM `weenie` WHERE `class_Id` = 4500052;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500052, 'lum4500052-lessonvoid2', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500052, 1, 8192) /* ItemType - Writable */
     , (4500052, 5, 0) /* EncumbranceVal */
     , (4500052, 16, 1) /* ItemUseable - No */
     , (4500052, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500052, 19, 2000) /* Value */
     , (4500052, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500052, 22, False) /* Inscribable */
     , (4500052, 51, True) /* VendorService */
     , (4500052, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500052, 1, 'Void Magic II') /* Name */
     , (4500052, 16, 'Teaches the 8 Void spells of level 2 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500052, 1, 0x02000155) /* Setup */
     , (4500052, 3, 0x20000014) /* SoundTable */
     , (4500052, 8, 0x06006E71) /* Icon */
     , (4500052, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500052, 50, 0x06006C35) /* IconOverlay - 2 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500052, 5388, 2) /* Corrosion II */
     , (4500052, 5396, 2) /* Corruption II */
     , (4500052, 5350, 2) /* Nether Bolt II */
     , (4500052, 5358, 2) /* Nether Streak II */
     , (4500052, 5340, 2) /* Destructive Curse II */
     , (4500052, 5372, 2) /* Festering Curse II */
     , (4500052, 5380, 2) /* Weakening Curse II */
     , (4500052, 5362, 2) /* Nether Arc II */;

DELETE FROM `weenie` WHERE `class_Id` = 4500053;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500053, 'lum4500053-lessonvoid3', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500053, 1, 8192) /* ItemType - Writable */
     , (4500053, 5, 0) /* EncumbranceVal */
     , (4500053, 16, 1) /* ItemUseable - No */
     , (4500053, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500053, 19, 10000) /* Value */
     , (4500053, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500053, 22, False) /* Inscribable */
     , (4500053, 51, True) /* VendorService */
     , (4500053, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500053, 1, 'Void Magic III') /* Name */
     , (4500053, 16, 'Teaches the 9 Void spells of level 3 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500053, 1, 0x02000155) /* Setup */
     , (4500053, 3, 0x20000014) /* SoundTable */
     , (4500053, 8, 0x06006E71) /* Icon */
     , (4500053, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500053, 50, 0x06006C36) /* IconOverlay - 3 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500053, 5389, 2) /* Corrosion III */
     , (4500053, 5397, 2) /* Corruption III */
     , (4500053, 5546, 2) /* Nether Blast III */
     , (4500053, 5351, 2) /* Nether Bolt III */
     , (4500053, 5359, 2) /* Nether Streak III */
     , (4500053, 5341, 2) /* Destructive Curse III */
     , (4500053, 5373, 2) /* Festering Curse III */
     , (4500053, 5381, 2) /* Weakening Curse III */
     , (4500053, 5363, 2) /* Nether Arc III */;

DELETE FROM `weenie` WHERE `class_Id` = 4500054;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500054, 'lum4500054-lessonvoid4', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500054, 1, 8192) /* ItemType - Writable */
     , (4500054, 5, 0) /* EncumbranceVal */
     , (4500054, 16, 1) /* ItemUseable - No */
     , (4500054, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500054, 19, 50000) /* Value */
     , (4500054, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500054, 22, False) /* Inscribable */
     , (4500054, 51, True) /* VendorService */
     , (4500054, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500054, 1, 'Void Magic IV') /* Name */
     , (4500054, 16, 'Teaches the 9 Void spells of level 4 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500054, 1, 0x02000155) /* Setup */
     , (4500054, 3, 0x20000014) /* SoundTable */
     , (4500054, 8, 0x06006E71) /* Icon */
     , (4500054, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500054, 50, 0x06006C37) /* IconOverlay - 4 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500054, 5390, 2) /* Corrosion IV */
     , (4500054, 5398, 2) /* Corruption IV */
     , (4500054, 5547, 2) /* Nether Blast IV */
     , (4500054, 5352, 2) /* Nether Bolt IV */
     , (4500054, 5360, 2) /* Nether Streak IV */
     , (4500054, 5342, 2) /* Destructive Curse IV */
     , (4500054, 5374, 2) /* Festering Curse IV */
     , (4500054, 5382, 2) /* Weakening Curse IV */
     , (4500054, 5364, 2) /* Nether Arc IV */;

DELETE FROM `weenie` WHERE `class_Id` = 4500055;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500055, 'lum4500055-lessonvoid5', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500055, 1, 8192) /* ItemType - Writable */
     , (4500055, 5, 0) /* EncumbranceVal */
     , (4500055, 16, 1) /* ItemUseable - No */
     , (4500055, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500055, 19, 100000) /* Value */
     , (4500055, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500055, 22, False) /* Inscribable */
     , (4500055, 51, True) /* VendorService */
     , (4500055, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500055, 1, 'Void Magic V') /* Name */
     , (4500055, 16, 'Teaches the 9 Void spells of level 5 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500055, 1, 0x02000155) /* Setup */
     , (4500055, 3, 0x20000014) /* SoundTable */
     , (4500055, 8, 0x06006E71) /* Icon */
     , (4500055, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500055, 50, 0x06006C38) /* IconOverlay - 5 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500055, 5391, 2) /* Corrosion V */
     , (4500055, 5399, 2) /* Corruption V */
     , (4500055, 5548, 2) /* Nether Blast V */
     , (4500055, 5353, 2) /* Nether Bolt V */
     , (4500055, 5345, 2) /* Nether Streak V */
     , (4500055, 5343, 2) /* Destructive Curse V */
     , (4500055, 5375, 2) /* Festering Curse V */
     , (4500055, 5383, 2) /* Weakening Curse V */
     , (4500055, 5365, 2) /* Nether Arc V */;

DELETE FROM `weenie` WHERE `class_Id` = 4500056;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500056, 'lum4500056-lessonvoid6', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500056, 1, 8192) /* ItemType - Writable */
     , (4500056, 5, 0) /* EncumbranceVal */
     , (4500056, 16, 1) /* ItemUseable - No */
     , (4500056, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500056, 19, 500000) /* Value */
     , (4500056, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500056, 22, False) /* Inscribable */
     , (4500056, 51, True) /* VendorService */
     , (4500056, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500056, 1, 'Void Magic VI') /* Name */
     , (4500056, 16, 'Teaches the 9 Void spells of level 6 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500056, 1, 0x02000155) /* Setup */
     , (4500056, 3, 0x20000014) /* SoundTable */
     , (4500056, 8, 0x06006E71) /* Icon */
     , (4500056, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500056, 50, 0x06006C39) /* IconOverlay - 6 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500056, 5392, 2) /* Corrosion VI */
     , (4500056, 5400, 2) /* Corruption VI */
     , (4500056, 5549, 2) /* Nether Blast VI */
     , (4500056, 5354, 2) /* Nether Bolt VI */
     , (4500056, 5346, 2) /* Nether Streak VI */
     , (4500056, 5344, 2) /* Destructive Curse VI */
     , (4500056, 5376, 2) /* Festering Curse VI */
     , (4500056, 5384, 2) /* Weakening Curse VI */
     , (4500056, 5366, 2) /* Nether Arc VI */;

DELETE FROM `weenie` WHERE `class_Id` = 4500057;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500057, 'lum4500057-lessonvoid7', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500057, 1, 8192) /* ItemType - Writable */
     , (4500057, 5, 0) /* EncumbranceVal */
     , (4500057, 16, 1) /* ItemUseable - No */
     , (4500057, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500057, 19, 1000000) /* Value */
     , (4500057, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500057, 22, False) /* Inscribable */
     , (4500057, 51, True) /* VendorService */
     , (4500057, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500057, 1, 'Void Magic VII') /* Name */
     , (4500057, 16, 'Teaches the 9 Void spells of level 7 as soon as you buy it. You need no skill in Void Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500057, 1, 0x02000155) /* Setup */
     , (4500057, 3, 0x20000014) /* SoundTable */
     , (4500057, 8, 0x06006E71) /* Icon */
     , (4500057, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500057, 50, 0x06006C3A) /* IconOverlay - 7 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500057, 5393, 2) /* Corrosion VII */
     , (4500057, 5401, 2) /* Corruption VII */
     , (4500057, 5550, 2) /* Nether Blast VII */
     , (4500057, 5355, 2) /* Nether Bolt VII */
     , (4500057, 5347, 2) /* Nether Streak VII */
     , (4500057, 5337, 2) /* Destructive Curse VII */
     , (4500057, 5377, 2) /* Festering Curse VII */
     , (4500057, 5385, 2) /* Weakening Curse VII */
     , (4500057, 5367, 2) /* Nether Arc VII */;
