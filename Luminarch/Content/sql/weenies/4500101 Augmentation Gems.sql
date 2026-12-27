-- Luminarch: augmentations. A gem for each augmentation, in the order of the enum Augment. The value is the price in Luminarch Coins (4500100). See Luminarch/AUGMENTATIONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500101;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500101, 'lum4500101-augcreature', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500101, 1, 2048) /* ItemType - Gem */
     , (4500101, 5, 0) /* EncumbranceVal */
     , (4500101, 11, 1000) /* MaxStackSize */
     , (4500101, 12, 1) /* StackSize */
     , (4500101, 13, 0) /* StackUnitEncumbrance */
     , (4500101, 15, 12) /* StackUnitValue */
     , (4500101, 16, 8) /* ItemUseable - Contained */
     , (4500101, 18, 1) /* UiEffects */
     , (4500101, 19, 12) /* Value */
     , (4500101, 33, 1) /* Bonded - it stays after death */
     , (4500101, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500101, 11, True) /* IgnoreCollisions */
     , (4500101, 13, True) /* Ethereal */
     , (4500101, 14, True) /* GravityStatus */
     , (4500101, 19, True) /* Attackable */
     , (4500101, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500101, 1, 'Creature Magic Augmentation Gem') /* Name */
     , (4500101, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500101, 16, 'With each Creature Magic augmentation, creature spells on yourself and against enemies are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500101, 20, 'Creature Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500101, 1, 0x02000179) /* Setup */
     , (4500101, 3, 0x20000014) /* SoundTable */
     , (4500101, 8, 0x06002B8A) /* Icon */
     , (4500101, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500102;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500102, 'lum4500102-augitem', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500102, 1, 2048) /* ItemType - Gem */
     , (4500102, 5, 0) /* EncumbranceVal */
     , (4500102, 11, 1000) /* MaxStackSize */
     , (4500102, 12, 1) /* StackSize */
     , (4500102, 13, 0) /* StackUnitEncumbrance */
     , (4500102, 15, 12) /* StackUnitValue */
     , (4500102, 16, 8) /* ItemUseable - Contained */
     , (4500102, 18, 1) /* UiEffects */
     , (4500102, 19, 12) /* Value */
     , (4500102, 33, 1) /* Bonded - it stays after death */
     , (4500102, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500102, 11, True) /* IgnoreCollisions */
     , (4500102, 13, True) /* Ethereal */
     , (4500102, 14, True) /* GravityStatus */
     , (4500102, 19, True) /* Attackable */
     , (4500102, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500102, 1, 'Item Magic Augmentation Gem') /* Name */
     , (4500102, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500102, 16, 'With each Item Magic augmentation, item spells on your gear and yourself are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500102, 20, 'Item Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500102, 1, 0x02000179) /* Setup */
     , (4500102, 3, 0x20000014) /* SoundTable */
     , (4500102, 8, 0x06002B9A) /* Icon */
     , (4500102, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500103;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500103, 'lum4500103-auglife', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500103, 1, 2048) /* ItemType - Gem */
     , (4500103, 5, 0) /* EncumbranceVal */
     , (4500103, 11, 1000) /* MaxStackSize */
     , (4500103, 12, 1) /* StackSize */
     , (4500103, 13, 0) /* StackUnitEncumbrance */
     , (4500103, 15, 15) /* StackUnitValue */
     , (4500103, 16, 8) /* ItemUseable - Contained */
     , (4500103, 18, 1) /* UiEffects */
     , (4500103, 19, 15) /* Value */
     , (4500103, 33, 1) /* Bonded - it stays after death */
     , (4500103, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500103, 11, True) /* IgnoreCollisions */
     , (4500103, 13, True) /* Ethereal */
     , (4500103, 14, True) /* GravityStatus */
     , (4500103, 19, True) /* Attackable */
     , (4500103, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500103, 1, 'Life Magic Augmentation Gem') /* Name */
     , (4500103, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500103, 16, 'With each Life Magic augmentation, life spells on yourself, heals and drains are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500103, 20, 'Life Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500103, 1, 0x02000179) /* Setup */
     , (4500103, 3, 0x20000014) /* SoundTable */
     , (4500103, 8, 0x06002B9C) /* Icon */
     , (4500103, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500104;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500104, 'lum4500104-augwar', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500104, 1, 2048) /* ItemType - Gem */
     , (4500104, 5, 0) /* EncumbranceVal */
     , (4500104, 11, 1000) /* MaxStackSize */
     , (4500104, 12, 1) /* StackSize */
     , (4500104, 13, 0) /* StackUnitEncumbrance */
     , (4500104, 15, 8) /* StackUnitValue */
     , (4500104, 16, 8) /* ItemUseable - Contained */
     , (4500104, 18, 1) /* UiEffects */
     , (4500104, 19, 8) /* Value */
     , (4500104, 33, 1) /* Bonded - it stays after death */
     , (4500104, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500104, 11, True) /* IgnoreCollisions */
     , (4500104, 13, True) /* Ethereal */
     , (4500104, 14, True) /* GravityStatus */
     , (4500104, 19, True) /* Attackable */
     , (4500104, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500104, 1, 'War Magic Augmentation Gem') /* Name */
     , (4500104, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500104, 16, 'With each War Magic augmentation, war spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500104, 20, 'War Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500104, 1, 0x02000179) /* Setup */
     , (4500104, 3, 0x20000014) /* SoundTable */
     , (4500104, 8, 0x06002B99) /* Icon */
     , (4500104, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500105;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500105, 'lum4500105-augvoid', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500105, 1, 2048) /* ItemType - Gem */
     , (4500105, 5, 0) /* EncumbranceVal */
     , (4500105, 11, 1000) /* MaxStackSize */
     , (4500105, 12, 1) /* StackSize */
     , (4500105, 13, 0) /* StackUnitEncumbrance */
     , (4500105, 15, 8) /* StackUnitValue */
     , (4500105, 16, 8) /* ItemUseable - Contained */
     , (4500105, 18, 1) /* UiEffects */
     , (4500105, 19, 8) /* Value */
     , (4500105, 33, 1) /* Bonded - it stays after death */
     , (4500105, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500105, 11, True) /* IgnoreCollisions */
     , (4500105, 13, True) /* Ethereal */
     , (4500105, 14, True) /* GravityStatus */
     , (4500105, 19, True) /* Attackable */
     , (4500105, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500105, 1, 'Void Magic Augmentation Gem') /* Name */
     , (4500105, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500105, 16, 'With each Void Magic augmentation, void spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500105, 20, 'Void Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500105, 1, 0x02000179) /* Setup */
     , (4500105, 3, 0x20000014) /* SoundTable */
     , (4500105, 8, 0x06006A88) /* Icon */
     , (4500105, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500106;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500106, 'lum4500106-augmelee', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500106, 1, 2048) /* ItemType - Gem */
     , (4500106, 5, 0) /* EncumbranceVal */
     , (4500106, 11, 1000) /* MaxStackSize */
     , (4500106, 12, 1) /* StackSize */
     , (4500106, 13, 0) /* StackUnitEncumbrance */
     , (4500106, 15, 8) /* StackUnitValue */
     , (4500106, 16, 8) /* ItemUseable - Contained */
     , (4500106, 18, 1) /* UiEffects */
     , (4500106, 19, 8) /* Value */
     , (4500106, 33, 1) /* Bonded - it stays after death */
     , (4500106, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500106, 11, True) /* IgnoreCollisions */
     , (4500106, 13, True) /* Ethereal */
     , (4500106, 14, True) /* GravityStatus */
     , (4500106, 19, True) /* Attackable */
     , (4500106, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500106, 1, 'Melee Augmentation Gem') /* Name */
     , (4500106, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500106, 16, 'With each Melee augmentation, melee weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500106, 20, 'Melee Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500106, 1, 0x02000179) /* Setup */
     , (4500106, 3, 0x20000014) /* SoundTable */
     , (4500106, 8, 0x06002B8B) /* Icon */
     , (4500106, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500107;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500107, 'lum4500107-augmissile', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500107, 1, 2048) /* ItemType - Gem */
     , (4500107, 5, 0) /* EncumbranceVal */
     , (4500107, 11, 1000) /* MaxStackSize */
     , (4500107, 12, 1) /* StackSize */
     , (4500107, 13, 0) /* StackUnitEncumbrance */
     , (4500107, 15, 8) /* StackUnitValue */
     , (4500107, 16, 8) /* ItemUseable - Contained */
     , (4500107, 18, 1) /* UiEffects */
     , (4500107, 19, 8) /* Value */
     , (4500107, 33, 1) /* Bonded - it stays after death */
     , (4500107, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500107, 11, True) /* IgnoreCollisions */
     , (4500107, 13, True) /* Ethereal */
     , (4500107, 14, True) /* GravityStatus */
     , (4500107, 19, True) /* Attackable */
     , (4500107, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500107, 1, 'Missile Augmentation Gem') /* Name */
     , (4500107, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500107, 16, 'With each Missile augmentation, missile weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500107, 20, 'Missile Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500107, 1, 0x02000179) /* Setup */
     , (4500107, 3, 0x20000014) /* SoundTable */
     , (4500107, 8, 0x06002B89) /* Icon */
     , (4500107, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500108;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500108, 'lum4500108-augsummon', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500108, 1, 2048) /* ItemType - Gem */
     , (4500108, 5, 0) /* EncumbranceVal */
     , (4500108, 11, 1000) /* MaxStackSize */
     , (4500108, 12, 1) /* StackSize */
     , (4500108, 13, 0) /* StackUnitEncumbrance */
     , (4500108, 15, 8) /* StackUnitValue */
     , (4500108, 16, 8) /* ItemUseable - Contained */
     , (4500108, 18, 1) /* UiEffects */
     , (4500108, 19, 8) /* Value */
     , (4500108, 33, 1) /* Bonded - it stays after death */
     , (4500108, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500108, 11, True) /* IgnoreCollisions */
     , (4500108, 13, True) /* Ethereal */
     , (4500108, 14, True) /* GravityStatus */
     , (4500108, 19, True) /* Attackable */
     , (4500108, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500108, 1, 'Summoning Augmentation Gem') /* Name */
     , (4500108, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500108, 16, 'With each Summoning augmentation, summoned creatures are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500108, 20, 'Summoning Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500108, 1, 0x02000179) /* Setup */
     , (4500108, 3, 0x20000014) /* SoundTable */
     , (4500108, 8, 0x06002B9B) /* Icon */
     , (4500108, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500109;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500109, 'lum4500109-augmeleedefense', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500109, 1, 2048) /* ItemType - Gem */
     , (4500109, 5, 0) /* EncumbranceVal */
     , (4500109, 11, 1000) /* MaxStackSize */
     , (4500109, 12, 1) /* StackSize */
     , (4500109, 13, 0) /* StackUnitEncumbrance */
     , (4500109, 15, 4) /* StackUnitValue */
     , (4500109, 16, 8) /* ItemUseable - Contained */
     , (4500109, 18, 1) /* UiEffects */
     , (4500109, 19, 4) /* Value */
     , (4500109, 33, 1) /* Bonded - it stays after death */
     , (4500109, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500109, 11, True) /* IgnoreCollisions */
     , (4500109, 13, True) /* Ethereal */
     , (4500109, 14, True) /* GravityStatus */
     , (4500109, 19, True) /* Attackable */
     , (4500109, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500109, 1, 'Melee Defense Augmentation Gem') /* Name */
     , (4500109, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500109, 16, 'With each Melee Defense augmentation, you defend better against melee attacks. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500109, 20, 'Melee Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500109, 1, 0x02000179) /* Setup */
     , (4500109, 3, 0x20000014) /* SoundTable */
     , (4500109, 8, 0x06002B7C) /* Icon */
     , (4500109, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500110;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500110, 'lum4500110-augmissiledefense', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500110, 1, 2048) /* ItemType - Gem */
     , (4500110, 5, 0) /* EncumbranceVal */
     , (4500110, 11, 1000) /* MaxStackSize */
     , (4500110, 12, 1) /* StackSize */
     , (4500110, 13, 0) /* StackUnitEncumbrance */
     , (4500110, 15, 4) /* StackUnitValue */
     , (4500110, 16, 8) /* ItemUseable - Contained */
     , (4500110, 18, 1) /* UiEffects */
     , (4500110, 19, 4) /* Value */
     , (4500110, 33, 1) /* Bonded - it stays after death */
     , (4500110, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500110, 11, True) /* IgnoreCollisions */
     , (4500110, 13, True) /* Ethereal */
     , (4500110, 14, True) /* GravityStatus */
     , (4500110, 19, True) /* Attackable */
     , (4500110, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500110, 1, 'Missile Defense Augmentation Gem') /* Name */
     , (4500110, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500110, 16, 'With each Missile Defense augmentation, you defend better against missiles. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500110, 20, 'Missile Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500110, 1, 0x02000179) /* Setup */
     , (4500110, 3, 0x20000014) /* SoundTable */
     , (4500110, 8, 0x06002B7B) /* Icon */
     , (4500110, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500111;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500111, 'lum4500111-augmagicdefense', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500111, 1, 2048) /* ItemType - Gem */
     , (4500111, 5, 0) /* EncumbranceVal */
     , (4500111, 11, 1000) /* MaxStackSize */
     , (4500111, 12, 1) /* StackSize */
     , (4500111, 13, 0) /* StackUnitEncumbrance */
     , (4500111, 15, 4) /* StackUnitValue */
     , (4500111, 16, 8) /* ItemUseable - Contained */
     , (4500111, 18, 1) /* UiEffects */
     , (4500111, 19, 4) /* Value */
     , (4500111, 33, 1) /* Bonded - it stays after death */
     , (4500111, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500111, 11, True) /* IgnoreCollisions */
     , (4500111, 13, True) /* Ethereal */
     , (4500111, 14, True) /* GravityStatus */
     , (4500111, 19, True) /* Attackable */
     , (4500111, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500111, 1, 'Magic Defense Augmentation Gem') /* Name */
     , (4500111, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500111, 16, 'With each Magic Defense augmentation, you defend better against magic. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500111, 20, 'Magic Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500111, 1, 0x02000179) /* Setup */
     , (4500111, 3, 0x20000014) /* SoundTable */
     , (4500111, 8, 0x06002B7A) /* Icon */
     , (4500111, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500112;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500112, 'lum4500112-augduration', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500112, 1, 2048) /* ItemType - Gem */
     , (4500112, 5, 0) /* EncumbranceVal */
     , (4500112, 11, 1000) /* MaxStackSize */
     , (4500112, 12, 1) /* StackSize */
     , (4500112, 13, 0) /* StackUnitEncumbrance */
     , (4500112, 15, 2) /* StackUnitValue */
     , (4500112, 16, 8) /* ItemUseable - Contained */
     , (4500112, 18, 1) /* UiEffects */
     , (4500112, 19, 2) /* Value */
     , (4500112, 33, 1) /* Bonded - it stays after death */
     , (4500112, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500112, 11, True) /* IgnoreCollisions */
     , (4500112, 13, True) /* Ethereal */
     , (4500112, 14, True) /* GravityStatus */
     , (4500112, 19, True) /* Attackable */
     , (4500112, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500112, 1, 'Duration Augmentation Gem') /* Name */
     , (4500112, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500112, 16, 'With each Duration augmentation, your spells last longer. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500112, 20, 'Duration Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500112, 1, 0x02000179) /* Setup */
     , (4500112, 3, 0x20000014) /* SoundTable */
     , (4500112, 8, 0x06002B8C) /* Icon */
     , (4500112, 22, 0x3400002B) /* PhysicsEffectTable */;

DELETE FROM `weenie` WHERE `class_Id` = 4500113;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500113, 'lum4500113-augspecialize', 38, '2026-12-27 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500113, 1, 2048) /* ItemType - Gem */
     , (4500113, 5, 0) /* EncumbranceVal */
     , (4500113, 11, 1000) /* MaxStackSize */
     , (4500113, 12, 1) /* StackSize */
     , (4500113, 13, 0) /* StackUnitEncumbrance */
     , (4500113, 15, 25) /* StackUnitValue */
     , (4500113, 16, 8) /* ItemUseable - Contained */
     , (4500113, 18, 1) /* UiEffects */
     , (4500113, 19, 25) /* Value */
     , (4500113, 33, 1) /* Bonded - it stays after death */
     , (4500113, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500113, 11, True) /* IgnoreCollisions */
     , (4500113, 13, True) /* Ethereal */
     , (4500113, 14, True) /* GravityStatus */
     , (4500113, 19, True) /* Attackable */
     , (4500113, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500113, 1, 'Specialization Augmentation Gem') /* Name */
     , (4500113, 14, 'Use this gem to raise the augmentation. It tells you what that costs, and asks first.') /* Use */
     , (4500113, 16, 'With each Specialization augmentation, you can specialize more skills. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500113, 20, 'Specialization Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500113, 1, 0x02000179) /* Setup */
     , (4500113, 3, 0x20000014) /* SoundTable */
     , (4500113, 8, 0x06002CAA) /* Icon */
     , (4500113, 22, 0x3400002B) /* PhysicsEffectTable */;
