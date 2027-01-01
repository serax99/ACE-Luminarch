-- Luminarch: augmentations. A gem of 1, 10, 50 and 100 for each augmentation, in the order of the enum Augment. The value is the price in Luminarch Coins (4500100). See Luminarch/AUGMENTATIONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500101;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500101, 'lum4500101-augcreature', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500101, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500101, 16, 'With each Creature Magic augmentation, creature spells on yourself and against enemies are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500101, 20, 'Creature Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500101, 1, 0x02000179) /* Setup */
     , (4500101, 3, 0x20000014) /* SoundTable */
     , (4500101, 8, 0x060013C8) /* Icon */
     , (4500101, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500101, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500102;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500102, 'lum4500102-augitem', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500102, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500102, 16, 'With each Item Magic augmentation, item spells on your gear and yourself are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500102, 20, 'Item Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500102, 1, 0x02000179) /* Setup */
     , (4500102, 3, 0x20000014) /* SoundTable */
     , (4500102, 8, 0x06001D0B) /* Icon */
     , (4500102, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500102, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500103;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500103, 'lum4500103-auglife', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500103, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500103, 16, 'With each Life Magic augmentation, life spells on yourself, heals and drains are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500103, 20, 'Life Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500103, 1, 0x02000179) /* Setup */
     , (4500103, 3, 0x20000014) /* SoundTable */
     , (4500103, 8, 0x060013CA) /* Icon */
     , (4500103, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500103, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500104;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500104, 'lum4500104-augwar', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500104, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500104, 16, 'With each War Magic augmentation, war spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500104, 20, 'War Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500104, 1, 0x02000179) /* Setup */
     , (4500104, 3, 0x20000014) /* SoundTable */
     , (4500104, 8, 0x06001CB1) /* Icon */
     , (4500104, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500104, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500105;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500105, 'lum4500105-augvoid', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500105, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500105, 16, 'With each Void Magic augmentation, void spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500105, 20, 'Void Magic Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500105, 1, 0x02000179) /* Setup */
     , (4500105, 3, 0x20000014) /* SoundTable */
     , (4500105, 8, 0x0600260F) /* Icon */
     , (4500105, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500105, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500106;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500106, 'lum4500106-augmelee', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500106, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500106, 16, 'With each Melee augmentation, melee weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500106, 20, 'Melee Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500106, 1, 0x02000179) /* Setup */
     , (4500106, 3, 0x20000014) /* SoundTable */
     , (4500106, 8, 0x0600335D) /* Icon */
     , (4500106, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500106, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500107;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500107, 'lum4500107-augmissile', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500107, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500107, 16, 'With each Missile augmentation, missile weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500107, 20, 'Missile Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500107, 1, 0x02000179) /* Setup */
     , (4500107, 3, 0x20000014) /* SoundTable */
     , (4500107, 8, 0x060013CE) /* Icon */
     , (4500107, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500107, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500108;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500108, 'lum4500108-augsummon', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500108, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500108, 16, 'With each Summoning augmentation, summoned creatures are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500108, 20, 'Summoning Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500108, 1, 0x02000179) /* Setup */
     , (4500108, 3, 0x20000014) /* SoundTable */
     , (4500108, 8, 0x060013C9) /* Icon */
     , (4500108, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500108, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500109;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500109, 'lum4500109-augmeleedefense', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500109, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500109, 16, 'With each Melee Defense augmentation, you defend better against melee attacks. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500109, 20, 'Melee Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500109, 1, 0x02000179) /* Setup */
     , (4500109, 3, 0x20000014) /* SoundTable */
     , (4500109, 8, 0x060013C7) /* Icon */
     , (4500109, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500109, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500110;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500110, 'lum4500110-augmissiledefense', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500110, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500110, 16, 'With each Missile Defense augmentation, you defend better against missiles. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500110, 20, 'Missile Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500110, 1, 0x02000179) /* Setup */
     , (4500110, 3, 0x20000014) /* SoundTable */
     , (4500110, 8, 0x060013CD) /* Icon */
     , (4500110, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500110, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500111;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500111, 'lum4500111-augmagicdefense', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500111, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500111, 16, 'With each Magic Defense augmentation, you defend better against magic. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500111, 20, 'Magic Defense Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500111, 1, 0x02000179) /* Setup */
     , (4500111, 3, 0x20000014) /* SoundTable */
     , (4500111, 8, 0x06007478) /* Icon */
     , (4500111, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500111, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500112;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500112, 'lum4500112-augduration', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500112, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500112, 16, 'With each Duration augmentation, your spells last longer. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500112, 20, 'Duration Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500112, 1, 0x02000179) /* Setup */
     , (4500112, 3, 0x20000014) /* SoundTable */
     , (4500112, 8, 0x06003346) /* Icon */
     , (4500112, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500112, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500113;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500113, 'lum4500113-augspecialize', 38, '2027-01-01 00:00:00') /* Gem */;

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
     , (4500113, 14, 'Use this gem to raise the augmentation. It shows what that costs, and asks first.') /* Use */
     , (4500113, 16, 'With each Specialization augmentation, you can specialize more skills. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500113, 20, 'Specialization Augmentation Gems') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500113, 1, 0x02000179) /* Setup */
     , (4500113, 3, 0x20000014) /* SoundTable */
     , (4500113, 8, 0x06002D32) /* Icon */
     , (4500113, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500113, 52, 0x060011D0) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500131;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500131, 'lum4500131-augcreature10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500131, 1, 2048) /* ItemType - Gem */
     , (4500131, 5, 0) /* EncumbranceVal */
     , (4500131, 11, 1000) /* MaxStackSize */
     , (4500131, 12, 1) /* StackSize */
     , (4500131, 13, 0) /* StackUnitEncumbrance */
     , (4500131, 15, 120) /* StackUnitValue */
     , (4500131, 16, 8) /* ItemUseable - Contained */
     , (4500131, 18, 1) /* UiEffects */
     , (4500131, 19, 120) /* Value */
     , (4500131, 33, 1) /* Bonded - it stays after death */
     , (4500131, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500131, 11, True) /* IgnoreCollisions */
     , (4500131, 13, True) /* Ethereal */
     , (4500131, 14, True) /* GravityStatus */
     , (4500131, 19, True) /* Attackable */
     , (4500131, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500131, 1, 'Creature Magic Augmentation Gem +10') /* Name */
     , (4500131, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500131, 16, 'With each Creature Magic augmentation, creature spells on yourself and against enemies are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500131, 20, 'Creature Magic Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500131, 1, 0x02000179) /* Setup */
     , (4500131, 3, 0x20000014) /* SoundTable */
     , (4500131, 8, 0x060013C8) /* Icon */
     , (4500131, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500131, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500132;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500132, 'lum4500132-augitem10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500132, 1, 2048) /* ItemType - Gem */
     , (4500132, 5, 0) /* EncumbranceVal */
     , (4500132, 11, 1000) /* MaxStackSize */
     , (4500132, 12, 1) /* StackSize */
     , (4500132, 13, 0) /* StackUnitEncumbrance */
     , (4500132, 15, 120) /* StackUnitValue */
     , (4500132, 16, 8) /* ItemUseable - Contained */
     , (4500132, 18, 1) /* UiEffects */
     , (4500132, 19, 120) /* Value */
     , (4500132, 33, 1) /* Bonded - it stays after death */
     , (4500132, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500132, 11, True) /* IgnoreCollisions */
     , (4500132, 13, True) /* Ethereal */
     , (4500132, 14, True) /* GravityStatus */
     , (4500132, 19, True) /* Attackable */
     , (4500132, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500132, 1, 'Item Magic Augmentation Gem +10') /* Name */
     , (4500132, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500132, 16, 'With each Item Magic augmentation, item spells on your gear and yourself are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500132, 20, 'Item Magic Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500132, 1, 0x02000179) /* Setup */
     , (4500132, 3, 0x20000014) /* SoundTable */
     , (4500132, 8, 0x06001D0B) /* Icon */
     , (4500132, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500132, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500133;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500133, 'lum4500133-auglife10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500133, 1, 2048) /* ItemType - Gem */
     , (4500133, 5, 0) /* EncumbranceVal */
     , (4500133, 11, 1000) /* MaxStackSize */
     , (4500133, 12, 1) /* StackSize */
     , (4500133, 13, 0) /* StackUnitEncumbrance */
     , (4500133, 15, 150) /* StackUnitValue */
     , (4500133, 16, 8) /* ItemUseable - Contained */
     , (4500133, 18, 1) /* UiEffects */
     , (4500133, 19, 150) /* Value */
     , (4500133, 33, 1) /* Bonded - it stays after death */
     , (4500133, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500133, 11, True) /* IgnoreCollisions */
     , (4500133, 13, True) /* Ethereal */
     , (4500133, 14, True) /* GravityStatus */
     , (4500133, 19, True) /* Attackable */
     , (4500133, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500133, 1, 'Life Magic Augmentation Gem +10') /* Name */
     , (4500133, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500133, 16, 'With each Life Magic augmentation, life spells on yourself, heals and drains are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500133, 20, 'Life Magic Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500133, 1, 0x02000179) /* Setup */
     , (4500133, 3, 0x20000014) /* SoundTable */
     , (4500133, 8, 0x060013CA) /* Icon */
     , (4500133, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500133, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500134;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500134, 'lum4500134-augwar10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500134, 1, 2048) /* ItemType - Gem */
     , (4500134, 5, 0) /* EncumbranceVal */
     , (4500134, 11, 1000) /* MaxStackSize */
     , (4500134, 12, 1) /* StackSize */
     , (4500134, 13, 0) /* StackUnitEncumbrance */
     , (4500134, 15, 80) /* StackUnitValue */
     , (4500134, 16, 8) /* ItemUseable - Contained */
     , (4500134, 18, 1) /* UiEffects */
     , (4500134, 19, 80) /* Value */
     , (4500134, 33, 1) /* Bonded - it stays after death */
     , (4500134, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500134, 11, True) /* IgnoreCollisions */
     , (4500134, 13, True) /* Ethereal */
     , (4500134, 14, True) /* GravityStatus */
     , (4500134, 19, True) /* Attackable */
     , (4500134, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500134, 1, 'War Magic Augmentation Gem +10') /* Name */
     , (4500134, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500134, 16, 'With each War Magic augmentation, war spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500134, 20, 'War Magic Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500134, 1, 0x02000179) /* Setup */
     , (4500134, 3, 0x20000014) /* SoundTable */
     , (4500134, 8, 0x06001CB1) /* Icon */
     , (4500134, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500134, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500135;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500135, 'lum4500135-augvoid10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500135, 1, 2048) /* ItemType - Gem */
     , (4500135, 5, 0) /* EncumbranceVal */
     , (4500135, 11, 1000) /* MaxStackSize */
     , (4500135, 12, 1) /* StackSize */
     , (4500135, 13, 0) /* StackUnitEncumbrance */
     , (4500135, 15, 80) /* StackUnitValue */
     , (4500135, 16, 8) /* ItemUseable - Contained */
     , (4500135, 18, 1) /* UiEffects */
     , (4500135, 19, 80) /* Value */
     , (4500135, 33, 1) /* Bonded - it stays after death */
     , (4500135, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500135, 11, True) /* IgnoreCollisions */
     , (4500135, 13, True) /* Ethereal */
     , (4500135, 14, True) /* GravityStatus */
     , (4500135, 19, True) /* Attackable */
     , (4500135, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500135, 1, 'Void Magic Augmentation Gem +10') /* Name */
     , (4500135, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500135, 16, 'With each Void Magic augmentation, void spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500135, 20, 'Void Magic Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500135, 1, 0x02000179) /* Setup */
     , (4500135, 3, 0x20000014) /* SoundTable */
     , (4500135, 8, 0x0600260F) /* Icon */
     , (4500135, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500135, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500136;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500136, 'lum4500136-augmelee10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500136, 1, 2048) /* ItemType - Gem */
     , (4500136, 5, 0) /* EncumbranceVal */
     , (4500136, 11, 1000) /* MaxStackSize */
     , (4500136, 12, 1) /* StackSize */
     , (4500136, 13, 0) /* StackUnitEncumbrance */
     , (4500136, 15, 80) /* StackUnitValue */
     , (4500136, 16, 8) /* ItemUseable - Contained */
     , (4500136, 18, 1) /* UiEffects */
     , (4500136, 19, 80) /* Value */
     , (4500136, 33, 1) /* Bonded - it stays after death */
     , (4500136, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500136, 11, True) /* IgnoreCollisions */
     , (4500136, 13, True) /* Ethereal */
     , (4500136, 14, True) /* GravityStatus */
     , (4500136, 19, True) /* Attackable */
     , (4500136, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500136, 1, 'Melee Augmentation Gem +10') /* Name */
     , (4500136, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500136, 16, 'With each Melee augmentation, melee weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500136, 20, 'Melee Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500136, 1, 0x02000179) /* Setup */
     , (4500136, 3, 0x20000014) /* SoundTable */
     , (4500136, 8, 0x0600335D) /* Icon */
     , (4500136, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500136, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500137;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500137, 'lum4500137-augmissile10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500137, 1, 2048) /* ItemType - Gem */
     , (4500137, 5, 0) /* EncumbranceVal */
     , (4500137, 11, 1000) /* MaxStackSize */
     , (4500137, 12, 1) /* StackSize */
     , (4500137, 13, 0) /* StackUnitEncumbrance */
     , (4500137, 15, 80) /* StackUnitValue */
     , (4500137, 16, 8) /* ItemUseable - Contained */
     , (4500137, 18, 1) /* UiEffects */
     , (4500137, 19, 80) /* Value */
     , (4500137, 33, 1) /* Bonded - it stays after death */
     , (4500137, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500137, 11, True) /* IgnoreCollisions */
     , (4500137, 13, True) /* Ethereal */
     , (4500137, 14, True) /* GravityStatus */
     , (4500137, 19, True) /* Attackable */
     , (4500137, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500137, 1, 'Missile Augmentation Gem +10') /* Name */
     , (4500137, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500137, 16, 'With each Missile augmentation, missile weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500137, 20, 'Missile Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500137, 1, 0x02000179) /* Setup */
     , (4500137, 3, 0x20000014) /* SoundTable */
     , (4500137, 8, 0x060013CE) /* Icon */
     , (4500137, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500137, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500138;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500138, 'lum4500138-augsummon10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500138, 1, 2048) /* ItemType - Gem */
     , (4500138, 5, 0) /* EncumbranceVal */
     , (4500138, 11, 1000) /* MaxStackSize */
     , (4500138, 12, 1) /* StackSize */
     , (4500138, 13, 0) /* StackUnitEncumbrance */
     , (4500138, 15, 80) /* StackUnitValue */
     , (4500138, 16, 8) /* ItemUseable - Contained */
     , (4500138, 18, 1) /* UiEffects */
     , (4500138, 19, 80) /* Value */
     , (4500138, 33, 1) /* Bonded - it stays after death */
     , (4500138, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500138, 11, True) /* IgnoreCollisions */
     , (4500138, 13, True) /* Ethereal */
     , (4500138, 14, True) /* GravityStatus */
     , (4500138, 19, True) /* Attackable */
     , (4500138, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500138, 1, 'Summoning Augmentation Gem +10') /* Name */
     , (4500138, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500138, 16, 'With each Summoning augmentation, summoned creatures are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500138, 20, 'Summoning Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500138, 1, 0x02000179) /* Setup */
     , (4500138, 3, 0x20000014) /* SoundTable */
     , (4500138, 8, 0x060013C9) /* Icon */
     , (4500138, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500138, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500139;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500139, 'lum4500139-augmeleedefense10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500139, 1, 2048) /* ItemType - Gem */
     , (4500139, 5, 0) /* EncumbranceVal */
     , (4500139, 11, 1000) /* MaxStackSize */
     , (4500139, 12, 1) /* StackSize */
     , (4500139, 13, 0) /* StackUnitEncumbrance */
     , (4500139, 15, 40) /* StackUnitValue */
     , (4500139, 16, 8) /* ItemUseable - Contained */
     , (4500139, 18, 1) /* UiEffects */
     , (4500139, 19, 40) /* Value */
     , (4500139, 33, 1) /* Bonded - it stays after death */
     , (4500139, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500139, 11, True) /* IgnoreCollisions */
     , (4500139, 13, True) /* Ethereal */
     , (4500139, 14, True) /* GravityStatus */
     , (4500139, 19, True) /* Attackable */
     , (4500139, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500139, 1, 'Melee Defense Augmentation Gem +10') /* Name */
     , (4500139, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500139, 16, 'With each Melee Defense augmentation, you defend better against melee attacks. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500139, 20, 'Melee Defense Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500139, 1, 0x02000179) /* Setup */
     , (4500139, 3, 0x20000014) /* SoundTable */
     , (4500139, 8, 0x060013C7) /* Icon */
     , (4500139, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500139, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500140;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500140, 'lum4500140-augmissiledefense10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500140, 1, 2048) /* ItemType - Gem */
     , (4500140, 5, 0) /* EncumbranceVal */
     , (4500140, 11, 1000) /* MaxStackSize */
     , (4500140, 12, 1) /* StackSize */
     , (4500140, 13, 0) /* StackUnitEncumbrance */
     , (4500140, 15, 40) /* StackUnitValue */
     , (4500140, 16, 8) /* ItemUseable - Contained */
     , (4500140, 18, 1) /* UiEffects */
     , (4500140, 19, 40) /* Value */
     , (4500140, 33, 1) /* Bonded - it stays after death */
     , (4500140, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500140, 11, True) /* IgnoreCollisions */
     , (4500140, 13, True) /* Ethereal */
     , (4500140, 14, True) /* GravityStatus */
     , (4500140, 19, True) /* Attackable */
     , (4500140, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500140, 1, 'Missile Defense Augmentation Gem +10') /* Name */
     , (4500140, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500140, 16, 'With each Missile Defense augmentation, you defend better against missiles. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500140, 20, 'Missile Defense Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500140, 1, 0x02000179) /* Setup */
     , (4500140, 3, 0x20000014) /* SoundTable */
     , (4500140, 8, 0x060013CD) /* Icon */
     , (4500140, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500140, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500141;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500141, 'lum4500141-augmagicdefense10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500141, 1, 2048) /* ItemType - Gem */
     , (4500141, 5, 0) /* EncumbranceVal */
     , (4500141, 11, 1000) /* MaxStackSize */
     , (4500141, 12, 1) /* StackSize */
     , (4500141, 13, 0) /* StackUnitEncumbrance */
     , (4500141, 15, 40) /* StackUnitValue */
     , (4500141, 16, 8) /* ItemUseable - Contained */
     , (4500141, 18, 1) /* UiEffects */
     , (4500141, 19, 40) /* Value */
     , (4500141, 33, 1) /* Bonded - it stays after death */
     , (4500141, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500141, 11, True) /* IgnoreCollisions */
     , (4500141, 13, True) /* Ethereal */
     , (4500141, 14, True) /* GravityStatus */
     , (4500141, 19, True) /* Attackable */
     , (4500141, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500141, 1, 'Magic Defense Augmentation Gem +10') /* Name */
     , (4500141, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500141, 16, 'With each Magic Defense augmentation, you defend better against magic. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500141, 20, 'Magic Defense Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500141, 1, 0x02000179) /* Setup */
     , (4500141, 3, 0x20000014) /* SoundTable */
     , (4500141, 8, 0x06007478) /* Icon */
     , (4500141, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500141, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500142;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500142, 'lum4500142-augduration10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500142, 1, 2048) /* ItemType - Gem */
     , (4500142, 5, 0) /* EncumbranceVal */
     , (4500142, 11, 1000) /* MaxStackSize */
     , (4500142, 12, 1) /* StackSize */
     , (4500142, 13, 0) /* StackUnitEncumbrance */
     , (4500142, 15, 20) /* StackUnitValue */
     , (4500142, 16, 8) /* ItemUseable - Contained */
     , (4500142, 18, 1) /* UiEffects */
     , (4500142, 19, 20) /* Value */
     , (4500142, 33, 1) /* Bonded - it stays after death */
     , (4500142, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500142, 11, True) /* IgnoreCollisions */
     , (4500142, 13, True) /* Ethereal */
     , (4500142, 14, True) /* GravityStatus */
     , (4500142, 19, True) /* Attackable */
     , (4500142, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500142, 1, 'Duration Augmentation Gem +10') /* Name */
     , (4500142, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500142, 16, 'With each Duration augmentation, your spells last longer. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500142, 20, 'Duration Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500142, 1, 0x02000179) /* Setup */
     , (4500142, 3, 0x20000014) /* SoundTable */
     , (4500142, 8, 0x06003346) /* Icon */
     , (4500142, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500142, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500143;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500143, 'lum4500143-augspecialize10', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500143, 1, 2048) /* ItemType - Gem */
     , (4500143, 5, 0) /* EncumbranceVal */
     , (4500143, 11, 1000) /* MaxStackSize */
     , (4500143, 12, 1) /* StackSize */
     , (4500143, 13, 0) /* StackUnitEncumbrance */
     , (4500143, 15, 250) /* StackUnitValue */
     , (4500143, 16, 8) /* ItemUseable - Contained */
     , (4500143, 18, 1) /* UiEffects */
     , (4500143, 19, 250) /* Value */
     , (4500143, 33, 1) /* Bonded - it stays after death */
     , (4500143, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500143, 11, True) /* IgnoreCollisions */
     , (4500143, 13, True) /* Ethereal */
     , (4500143, 14, True) /* GravityStatus */
     , (4500143, 19, True) /* Attackable */
     , (4500143, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500143, 1, 'Specialization Augmentation Gem +10') /* Name */
     , (4500143, 14, 'Use this gem to raise the augmentation by 10. It shows what that costs, and asks first.') /* Use */
     , (4500143, 16, 'With each Specialization augmentation, you can specialize more skills. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500143, 20, 'Specialization Augmentation Gems +10') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500143, 1, 0x02000179) /* Setup */
     , (4500143, 3, 0x20000014) /* SoundTable */
     , (4500143, 8, 0x06002D32) /* Icon */
     , (4500143, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500143, 52, 0x060033C2) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500151;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500151, 'lum4500151-augcreature50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500151, 1, 2048) /* ItemType - Gem */
     , (4500151, 5, 0) /* EncumbranceVal */
     , (4500151, 11, 1000) /* MaxStackSize */
     , (4500151, 12, 1) /* StackSize */
     , (4500151, 13, 0) /* StackUnitEncumbrance */
     , (4500151, 15, 600) /* StackUnitValue */
     , (4500151, 16, 8) /* ItemUseable - Contained */
     , (4500151, 18, 1) /* UiEffects */
     , (4500151, 19, 600) /* Value */
     , (4500151, 33, 1) /* Bonded - it stays after death */
     , (4500151, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500151, 11, True) /* IgnoreCollisions */
     , (4500151, 13, True) /* Ethereal */
     , (4500151, 14, True) /* GravityStatus */
     , (4500151, 19, True) /* Attackable */
     , (4500151, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500151, 1, 'Creature Magic Augmentation Gem +50') /* Name */
     , (4500151, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500151, 16, 'With each Creature Magic augmentation, creature spells on yourself and against enemies are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500151, 20, 'Creature Magic Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500151, 1, 0x02000179) /* Setup */
     , (4500151, 3, 0x20000014) /* SoundTable */
     , (4500151, 8, 0x060013C8) /* Icon */
     , (4500151, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500151, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500152;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500152, 'lum4500152-augitem50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500152, 1, 2048) /* ItemType - Gem */
     , (4500152, 5, 0) /* EncumbranceVal */
     , (4500152, 11, 1000) /* MaxStackSize */
     , (4500152, 12, 1) /* StackSize */
     , (4500152, 13, 0) /* StackUnitEncumbrance */
     , (4500152, 15, 600) /* StackUnitValue */
     , (4500152, 16, 8) /* ItemUseable - Contained */
     , (4500152, 18, 1) /* UiEffects */
     , (4500152, 19, 600) /* Value */
     , (4500152, 33, 1) /* Bonded - it stays after death */
     , (4500152, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500152, 11, True) /* IgnoreCollisions */
     , (4500152, 13, True) /* Ethereal */
     , (4500152, 14, True) /* GravityStatus */
     , (4500152, 19, True) /* Attackable */
     , (4500152, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500152, 1, 'Item Magic Augmentation Gem +50') /* Name */
     , (4500152, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500152, 16, 'With each Item Magic augmentation, item spells on your gear and yourself are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500152, 20, 'Item Magic Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500152, 1, 0x02000179) /* Setup */
     , (4500152, 3, 0x20000014) /* SoundTable */
     , (4500152, 8, 0x06001D0B) /* Icon */
     , (4500152, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500152, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500153;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500153, 'lum4500153-auglife50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500153, 1, 2048) /* ItemType - Gem */
     , (4500153, 5, 0) /* EncumbranceVal */
     , (4500153, 11, 1000) /* MaxStackSize */
     , (4500153, 12, 1) /* StackSize */
     , (4500153, 13, 0) /* StackUnitEncumbrance */
     , (4500153, 15, 750) /* StackUnitValue */
     , (4500153, 16, 8) /* ItemUseable - Contained */
     , (4500153, 18, 1) /* UiEffects */
     , (4500153, 19, 750) /* Value */
     , (4500153, 33, 1) /* Bonded - it stays after death */
     , (4500153, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500153, 11, True) /* IgnoreCollisions */
     , (4500153, 13, True) /* Ethereal */
     , (4500153, 14, True) /* GravityStatus */
     , (4500153, 19, True) /* Attackable */
     , (4500153, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500153, 1, 'Life Magic Augmentation Gem +50') /* Name */
     , (4500153, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500153, 16, 'With each Life Magic augmentation, life spells on yourself, heals and drains are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500153, 20, 'Life Magic Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500153, 1, 0x02000179) /* Setup */
     , (4500153, 3, 0x20000014) /* SoundTable */
     , (4500153, 8, 0x060013CA) /* Icon */
     , (4500153, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500153, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500154;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500154, 'lum4500154-augwar50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500154, 1, 2048) /* ItemType - Gem */
     , (4500154, 5, 0) /* EncumbranceVal */
     , (4500154, 11, 1000) /* MaxStackSize */
     , (4500154, 12, 1) /* StackSize */
     , (4500154, 13, 0) /* StackUnitEncumbrance */
     , (4500154, 15, 400) /* StackUnitValue */
     , (4500154, 16, 8) /* ItemUseable - Contained */
     , (4500154, 18, 1) /* UiEffects */
     , (4500154, 19, 400) /* Value */
     , (4500154, 33, 1) /* Bonded - it stays after death */
     , (4500154, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500154, 11, True) /* IgnoreCollisions */
     , (4500154, 13, True) /* Ethereal */
     , (4500154, 14, True) /* GravityStatus */
     , (4500154, 19, True) /* Attackable */
     , (4500154, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500154, 1, 'War Magic Augmentation Gem +50') /* Name */
     , (4500154, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500154, 16, 'With each War Magic augmentation, war spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500154, 20, 'War Magic Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500154, 1, 0x02000179) /* Setup */
     , (4500154, 3, 0x20000014) /* SoundTable */
     , (4500154, 8, 0x06001CB1) /* Icon */
     , (4500154, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500154, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500155;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500155, 'lum4500155-augvoid50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500155, 1, 2048) /* ItemType - Gem */
     , (4500155, 5, 0) /* EncumbranceVal */
     , (4500155, 11, 1000) /* MaxStackSize */
     , (4500155, 12, 1) /* StackSize */
     , (4500155, 13, 0) /* StackUnitEncumbrance */
     , (4500155, 15, 400) /* StackUnitValue */
     , (4500155, 16, 8) /* ItemUseable - Contained */
     , (4500155, 18, 1) /* UiEffects */
     , (4500155, 19, 400) /* Value */
     , (4500155, 33, 1) /* Bonded - it stays after death */
     , (4500155, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500155, 11, True) /* IgnoreCollisions */
     , (4500155, 13, True) /* Ethereal */
     , (4500155, 14, True) /* GravityStatus */
     , (4500155, 19, True) /* Attackable */
     , (4500155, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500155, 1, 'Void Magic Augmentation Gem +50') /* Name */
     , (4500155, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500155, 16, 'With each Void Magic augmentation, void spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500155, 20, 'Void Magic Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500155, 1, 0x02000179) /* Setup */
     , (4500155, 3, 0x20000014) /* SoundTable */
     , (4500155, 8, 0x0600260F) /* Icon */
     , (4500155, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500155, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500156;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500156, 'lum4500156-augmelee50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500156, 1, 2048) /* ItemType - Gem */
     , (4500156, 5, 0) /* EncumbranceVal */
     , (4500156, 11, 1000) /* MaxStackSize */
     , (4500156, 12, 1) /* StackSize */
     , (4500156, 13, 0) /* StackUnitEncumbrance */
     , (4500156, 15, 400) /* StackUnitValue */
     , (4500156, 16, 8) /* ItemUseable - Contained */
     , (4500156, 18, 1) /* UiEffects */
     , (4500156, 19, 400) /* Value */
     , (4500156, 33, 1) /* Bonded - it stays after death */
     , (4500156, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500156, 11, True) /* IgnoreCollisions */
     , (4500156, 13, True) /* Ethereal */
     , (4500156, 14, True) /* GravityStatus */
     , (4500156, 19, True) /* Attackable */
     , (4500156, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500156, 1, 'Melee Augmentation Gem +50') /* Name */
     , (4500156, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500156, 16, 'With each Melee augmentation, melee weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500156, 20, 'Melee Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500156, 1, 0x02000179) /* Setup */
     , (4500156, 3, 0x20000014) /* SoundTable */
     , (4500156, 8, 0x0600335D) /* Icon */
     , (4500156, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500156, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500157;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500157, 'lum4500157-augmissile50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500157, 1, 2048) /* ItemType - Gem */
     , (4500157, 5, 0) /* EncumbranceVal */
     , (4500157, 11, 1000) /* MaxStackSize */
     , (4500157, 12, 1) /* StackSize */
     , (4500157, 13, 0) /* StackUnitEncumbrance */
     , (4500157, 15, 400) /* StackUnitValue */
     , (4500157, 16, 8) /* ItemUseable - Contained */
     , (4500157, 18, 1) /* UiEffects */
     , (4500157, 19, 400) /* Value */
     , (4500157, 33, 1) /* Bonded - it stays after death */
     , (4500157, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500157, 11, True) /* IgnoreCollisions */
     , (4500157, 13, True) /* Ethereal */
     , (4500157, 14, True) /* GravityStatus */
     , (4500157, 19, True) /* Attackable */
     , (4500157, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500157, 1, 'Missile Augmentation Gem +50') /* Name */
     , (4500157, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500157, 16, 'With each Missile augmentation, missile weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500157, 20, 'Missile Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500157, 1, 0x02000179) /* Setup */
     , (4500157, 3, 0x20000014) /* SoundTable */
     , (4500157, 8, 0x060013CE) /* Icon */
     , (4500157, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500157, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500158;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500158, 'lum4500158-augsummon50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500158, 1, 2048) /* ItemType - Gem */
     , (4500158, 5, 0) /* EncumbranceVal */
     , (4500158, 11, 1000) /* MaxStackSize */
     , (4500158, 12, 1) /* StackSize */
     , (4500158, 13, 0) /* StackUnitEncumbrance */
     , (4500158, 15, 400) /* StackUnitValue */
     , (4500158, 16, 8) /* ItemUseable - Contained */
     , (4500158, 18, 1) /* UiEffects */
     , (4500158, 19, 400) /* Value */
     , (4500158, 33, 1) /* Bonded - it stays after death */
     , (4500158, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500158, 11, True) /* IgnoreCollisions */
     , (4500158, 13, True) /* Ethereal */
     , (4500158, 14, True) /* GravityStatus */
     , (4500158, 19, True) /* Attackable */
     , (4500158, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500158, 1, 'Summoning Augmentation Gem +50') /* Name */
     , (4500158, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500158, 16, 'With each Summoning augmentation, summoned creatures are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500158, 20, 'Summoning Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500158, 1, 0x02000179) /* Setup */
     , (4500158, 3, 0x20000014) /* SoundTable */
     , (4500158, 8, 0x060013C9) /* Icon */
     , (4500158, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500158, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500159;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500159, 'lum4500159-augmeleedefense50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500159, 1, 2048) /* ItemType - Gem */
     , (4500159, 5, 0) /* EncumbranceVal */
     , (4500159, 11, 1000) /* MaxStackSize */
     , (4500159, 12, 1) /* StackSize */
     , (4500159, 13, 0) /* StackUnitEncumbrance */
     , (4500159, 15, 200) /* StackUnitValue */
     , (4500159, 16, 8) /* ItemUseable - Contained */
     , (4500159, 18, 1) /* UiEffects */
     , (4500159, 19, 200) /* Value */
     , (4500159, 33, 1) /* Bonded - it stays after death */
     , (4500159, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500159, 11, True) /* IgnoreCollisions */
     , (4500159, 13, True) /* Ethereal */
     , (4500159, 14, True) /* GravityStatus */
     , (4500159, 19, True) /* Attackable */
     , (4500159, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500159, 1, 'Melee Defense Augmentation Gem +50') /* Name */
     , (4500159, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500159, 16, 'With each Melee Defense augmentation, you defend better against melee attacks. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500159, 20, 'Melee Defense Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500159, 1, 0x02000179) /* Setup */
     , (4500159, 3, 0x20000014) /* SoundTable */
     , (4500159, 8, 0x060013C7) /* Icon */
     , (4500159, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500159, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500160;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500160, 'lum4500160-augmissiledefense50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500160, 1, 2048) /* ItemType - Gem */
     , (4500160, 5, 0) /* EncumbranceVal */
     , (4500160, 11, 1000) /* MaxStackSize */
     , (4500160, 12, 1) /* StackSize */
     , (4500160, 13, 0) /* StackUnitEncumbrance */
     , (4500160, 15, 200) /* StackUnitValue */
     , (4500160, 16, 8) /* ItemUseable - Contained */
     , (4500160, 18, 1) /* UiEffects */
     , (4500160, 19, 200) /* Value */
     , (4500160, 33, 1) /* Bonded - it stays after death */
     , (4500160, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500160, 11, True) /* IgnoreCollisions */
     , (4500160, 13, True) /* Ethereal */
     , (4500160, 14, True) /* GravityStatus */
     , (4500160, 19, True) /* Attackable */
     , (4500160, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500160, 1, 'Missile Defense Augmentation Gem +50') /* Name */
     , (4500160, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500160, 16, 'With each Missile Defense augmentation, you defend better against missiles. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500160, 20, 'Missile Defense Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500160, 1, 0x02000179) /* Setup */
     , (4500160, 3, 0x20000014) /* SoundTable */
     , (4500160, 8, 0x060013CD) /* Icon */
     , (4500160, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500160, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500161;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500161, 'lum4500161-augmagicdefense50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500161, 1, 2048) /* ItemType - Gem */
     , (4500161, 5, 0) /* EncumbranceVal */
     , (4500161, 11, 1000) /* MaxStackSize */
     , (4500161, 12, 1) /* StackSize */
     , (4500161, 13, 0) /* StackUnitEncumbrance */
     , (4500161, 15, 200) /* StackUnitValue */
     , (4500161, 16, 8) /* ItemUseable - Contained */
     , (4500161, 18, 1) /* UiEffects */
     , (4500161, 19, 200) /* Value */
     , (4500161, 33, 1) /* Bonded - it stays after death */
     , (4500161, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500161, 11, True) /* IgnoreCollisions */
     , (4500161, 13, True) /* Ethereal */
     , (4500161, 14, True) /* GravityStatus */
     , (4500161, 19, True) /* Attackable */
     , (4500161, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500161, 1, 'Magic Defense Augmentation Gem +50') /* Name */
     , (4500161, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500161, 16, 'With each Magic Defense augmentation, you defend better against magic. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500161, 20, 'Magic Defense Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500161, 1, 0x02000179) /* Setup */
     , (4500161, 3, 0x20000014) /* SoundTable */
     , (4500161, 8, 0x06007478) /* Icon */
     , (4500161, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500161, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500162;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500162, 'lum4500162-augduration50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500162, 1, 2048) /* ItemType - Gem */
     , (4500162, 5, 0) /* EncumbranceVal */
     , (4500162, 11, 1000) /* MaxStackSize */
     , (4500162, 12, 1) /* StackSize */
     , (4500162, 13, 0) /* StackUnitEncumbrance */
     , (4500162, 15, 100) /* StackUnitValue */
     , (4500162, 16, 8) /* ItemUseable - Contained */
     , (4500162, 18, 1) /* UiEffects */
     , (4500162, 19, 100) /* Value */
     , (4500162, 33, 1) /* Bonded - it stays after death */
     , (4500162, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500162, 11, True) /* IgnoreCollisions */
     , (4500162, 13, True) /* Ethereal */
     , (4500162, 14, True) /* GravityStatus */
     , (4500162, 19, True) /* Attackable */
     , (4500162, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500162, 1, 'Duration Augmentation Gem +50') /* Name */
     , (4500162, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500162, 16, 'With each Duration augmentation, your spells last longer. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500162, 20, 'Duration Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500162, 1, 0x02000179) /* Setup */
     , (4500162, 3, 0x20000014) /* SoundTable */
     , (4500162, 8, 0x06003346) /* Icon */
     , (4500162, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500162, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500163;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500163, 'lum4500163-augspecialize50', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500163, 1, 2048) /* ItemType - Gem */
     , (4500163, 5, 0) /* EncumbranceVal */
     , (4500163, 11, 1000) /* MaxStackSize */
     , (4500163, 12, 1) /* StackSize */
     , (4500163, 13, 0) /* StackUnitEncumbrance */
     , (4500163, 15, 1250) /* StackUnitValue */
     , (4500163, 16, 8) /* ItemUseable - Contained */
     , (4500163, 18, 1) /* UiEffects */
     , (4500163, 19, 1250) /* Value */
     , (4500163, 33, 1) /* Bonded - it stays after death */
     , (4500163, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500163, 11, True) /* IgnoreCollisions */
     , (4500163, 13, True) /* Ethereal */
     , (4500163, 14, True) /* GravityStatus */
     , (4500163, 19, True) /* Attackable */
     , (4500163, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500163, 1, 'Specialization Augmentation Gem +50') /* Name */
     , (4500163, 14, 'Use this gem to raise the augmentation by 50. It shows what that costs, and asks first.') /* Use */
     , (4500163, 16, 'With each Specialization augmentation, you can specialize more skills. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500163, 20, 'Specialization Augmentation Gems +50') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500163, 1, 0x02000179) /* Setup */
     , (4500163, 3, 0x20000014) /* SoundTable */
     , (4500163, 8, 0x06002D32) /* Icon */
     , (4500163, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500163, 52, 0x060033C3) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500171;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500171, 'lum4500171-augcreature100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500171, 1, 2048) /* ItemType - Gem */
     , (4500171, 5, 0) /* EncumbranceVal */
     , (4500171, 11, 1000) /* MaxStackSize */
     , (4500171, 12, 1) /* StackSize */
     , (4500171, 13, 0) /* StackUnitEncumbrance */
     , (4500171, 15, 1200) /* StackUnitValue */
     , (4500171, 16, 8) /* ItemUseable - Contained */
     , (4500171, 18, 1) /* UiEffects */
     , (4500171, 19, 1200) /* Value */
     , (4500171, 33, 1) /* Bonded - it stays after death */
     , (4500171, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500171, 11, True) /* IgnoreCollisions */
     , (4500171, 13, True) /* Ethereal */
     , (4500171, 14, True) /* GravityStatus */
     , (4500171, 19, True) /* Attackable */
     , (4500171, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500171, 1, 'Creature Magic Augmentation Gem +100') /* Name */
     , (4500171, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500171, 16, 'With each Creature Magic augmentation, creature spells on yourself and against enemies are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500171, 20, 'Creature Magic Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500171, 1, 0x02000179) /* Setup */
     , (4500171, 3, 0x20000014) /* SoundTable */
     , (4500171, 8, 0x060013C8) /* Icon */
     , (4500171, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500171, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500172;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500172, 'lum4500172-augitem100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500172, 1, 2048) /* ItemType - Gem */
     , (4500172, 5, 0) /* EncumbranceVal */
     , (4500172, 11, 1000) /* MaxStackSize */
     , (4500172, 12, 1) /* StackSize */
     , (4500172, 13, 0) /* StackUnitEncumbrance */
     , (4500172, 15, 1200) /* StackUnitValue */
     , (4500172, 16, 8) /* ItemUseable - Contained */
     , (4500172, 18, 1) /* UiEffects */
     , (4500172, 19, 1200) /* Value */
     , (4500172, 33, 1) /* Bonded - it stays after death */
     , (4500172, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500172, 11, True) /* IgnoreCollisions */
     , (4500172, 13, True) /* Ethereal */
     , (4500172, 14, True) /* GravityStatus */
     , (4500172, 19, True) /* Attackable */
     , (4500172, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500172, 1, 'Item Magic Augmentation Gem +100') /* Name */
     , (4500172, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500172, 16, 'With each Item Magic augmentation, item spells on your gear and yourself are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500172, 20, 'Item Magic Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500172, 1, 0x02000179) /* Setup */
     , (4500172, 3, 0x20000014) /* SoundTable */
     , (4500172, 8, 0x06001D0B) /* Icon */
     , (4500172, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500172, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500173;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500173, 'lum4500173-auglife100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500173, 1, 2048) /* ItemType - Gem */
     , (4500173, 5, 0) /* EncumbranceVal */
     , (4500173, 11, 1000) /* MaxStackSize */
     , (4500173, 12, 1) /* StackSize */
     , (4500173, 13, 0) /* StackUnitEncumbrance */
     , (4500173, 15, 1500) /* StackUnitValue */
     , (4500173, 16, 8) /* ItemUseable - Contained */
     , (4500173, 18, 1) /* UiEffects */
     , (4500173, 19, 1500) /* Value */
     , (4500173, 33, 1) /* Bonded - it stays after death */
     , (4500173, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500173, 11, True) /* IgnoreCollisions */
     , (4500173, 13, True) /* Ethereal */
     , (4500173, 14, True) /* GravityStatus */
     , (4500173, 19, True) /* Attackable */
     , (4500173, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500173, 1, 'Life Magic Augmentation Gem +100') /* Name */
     , (4500173, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500173, 16, 'With each Life Magic augmentation, life spells on yourself, heals and drains are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500173, 20, 'Life Magic Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500173, 1, 0x02000179) /* Setup */
     , (4500173, 3, 0x20000014) /* SoundTable */
     , (4500173, 8, 0x060013CA) /* Icon */
     , (4500173, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500173, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500174;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500174, 'lum4500174-augwar100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500174, 1, 2048) /* ItemType - Gem */
     , (4500174, 5, 0) /* EncumbranceVal */
     , (4500174, 11, 1000) /* MaxStackSize */
     , (4500174, 12, 1) /* StackSize */
     , (4500174, 13, 0) /* StackUnitEncumbrance */
     , (4500174, 15, 800) /* StackUnitValue */
     , (4500174, 16, 8) /* ItemUseable - Contained */
     , (4500174, 18, 1) /* UiEffects */
     , (4500174, 19, 800) /* Value */
     , (4500174, 33, 1) /* Bonded - it stays after death */
     , (4500174, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500174, 11, True) /* IgnoreCollisions */
     , (4500174, 13, True) /* Ethereal */
     , (4500174, 14, True) /* GravityStatus */
     , (4500174, 19, True) /* Attackable */
     , (4500174, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500174, 1, 'War Magic Augmentation Gem +100') /* Name */
     , (4500174, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500174, 16, 'With each War Magic augmentation, war spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500174, 20, 'War Magic Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500174, 1, 0x02000179) /* Setup */
     , (4500174, 3, 0x20000014) /* SoundTable */
     , (4500174, 8, 0x06001CB1) /* Icon */
     , (4500174, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500174, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500175;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500175, 'lum4500175-augvoid100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500175, 1, 2048) /* ItemType - Gem */
     , (4500175, 5, 0) /* EncumbranceVal */
     , (4500175, 11, 1000) /* MaxStackSize */
     , (4500175, 12, 1) /* StackSize */
     , (4500175, 13, 0) /* StackUnitEncumbrance */
     , (4500175, 15, 800) /* StackUnitValue */
     , (4500175, 16, 8) /* ItemUseable - Contained */
     , (4500175, 18, 1) /* UiEffects */
     , (4500175, 19, 800) /* Value */
     , (4500175, 33, 1) /* Bonded - it stays after death */
     , (4500175, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500175, 11, True) /* IgnoreCollisions */
     , (4500175, 13, True) /* Ethereal */
     , (4500175, 14, True) /* GravityStatus */
     , (4500175, 19, True) /* Attackable */
     , (4500175, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500175, 1, 'Void Magic Augmentation Gem +100') /* Name */
     , (4500175, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500175, 16, 'With each Void Magic augmentation, void spells do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500175, 20, 'Void Magic Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500175, 1, 0x02000179) /* Setup */
     , (4500175, 3, 0x20000014) /* SoundTable */
     , (4500175, 8, 0x0600260F) /* Icon */
     , (4500175, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500175, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500176;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500176, 'lum4500176-augmelee100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500176, 1, 2048) /* ItemType - Gem */
     , (4500176, 5, 0) /* EncumbranceVal */
     , (4500176, 11, 1000) /* MaxStackSize */
     , (4500176, 12, 1) /* StackSize */
     , (4500176, 13, 0) /* StackUnitEncumbrance */
     , (4500176, 15, 800) /* StackUnitValue */
     , (4500176, 16, 8) /* ItemUseable - Contained */
     , (4500176, 18, 1) /* UiEffects */
     , (4500176, 19, 800) /* Value */
     , (4500176, 33, 1) /* Bonded - it stays after death */
     , (4500176, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500176, 11, True) /* IgnoreCollisions */
     , (4500176, 13, True) /* Ethereal */
     , (4500176, 14, True) /* GravityStatus */
     , (4500176, 19, True) /* Attackable */
     , (4500176, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500176, 1, 'Melee Augmentation Gem +100') /* Name */
     , (4500176, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500176, 16, 'With each Melee augmentation, melee weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500176, 20, 'Melee Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500176, 1, 0x02000179) /* Setup */
     , (4500176, 3, 0x20000014) /* SoundTable */
     , (4500176, 8, 0x0600335D) /* Icon */
     , (4500176, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500176, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500177;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500177, 'lum4500177-augmissile100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500177, 1, 2048) /* ItemType - Gem */
     , (4500177, 5, 0) /* EncumbranceVal */
     , (4500177, 11, 1000) /* MaxStackSize */
     , (4500177, 12, 1) /* StackSize */
     , (4500177, 13, 0) /* StackUnitEncumbrance */
     , (4500177, 15, 800) /* StackUnitValue */
     , (4500177, 16, 8) /* ItemUseable - Contained */
     , (4500177, 18, 1) /* UiEffects */
     , (4500177, 19, 800) /* Value */
     , (4500177, 33, 1) /* Bonded - it stays after death */
     , (4500177, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500177, 11, True) /* IgnoreCollisions */
     , (4500177, 13, True) /* Ethereal */
     , (4500177, 14, True) /* GravityStatus */
     , (4500177, 19, True) /* Attackable */
     , (4500177, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500177, 1, 'Missile Augmentation Gem +100') /* Name */
     , (4500177, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500177, 16, 'With each Missile augmentation, missile weapons do more damage. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500177, 20, 'Missile Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500177, 1, 0x02000179) /* Setup */
     , (4500177, 3, 0x20000014) /* SoundTable */
     , (4500177, 8, 0x060013CE) /* Icon */
     , (4500177, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500177, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500178;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500178, 'lum4500178-augsummon100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500178, 1, 2048) /* ItemType - Gem */
     , (4500178, 5, 0) /* EncumbranceVal */
     , (4500178, 11, 1000) /* MaxStackSize */
     , (4500178, 12, 1) /* StackSize */
     , (4500178, 13, 0) /* StackUnitEncumbrance */
     , (4500178, 15, 800) /* StackUnitValue */
     , (4500178, 16, 8) /* ItemUseable - Contained */
     , (4500178, 18, 1) /* UiEffects */
     , (4500178, 19, 800) /* Value */
     , (4500178, 33, 1) /* Bonded - it stays after death */
     , (4500178, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500178, 11, True) /* IgnoreCollisions */
     , (4500178, 13, True) /* Ethereal */
     , (4500178, 14, True) /* GravityStatus */
     , (4500178, 19, True) /* Attackable */
     , (4500178, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500178, 1, 'Summoning Augmentation Gem +100') /* Name */
     , (4500178, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500178, 16, 'With each Summoning augmentation, summoned creatures are stronger. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500178, 20, 'Summoning Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500178, 1, 0x02000179) /* Setup */
     , (4500178, 3, 0x20000014) /* SoundTable */
     , (4500178, 8, 0x060013C9) /* Icon */
     , (4500178, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500178, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500179;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500179, 'lum4500179-augmeleedefense100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500179, 1, 2048) /* ItemType - Gem */
     , (4500179, 5, 0) /* EncumbranceVal */
     , (4500179, 11, 1000) /* MaxStackSize */
     , (4500179, 12, 1) /* StackSize */
     , (4500179, 13, 0) /* StackUnitEncumbrance */
     , (4500179, 15, 400) /* StackUnitValue */
     , (4500179, 16, 8) /* ItemUseable - Contained */
     , (4500179, 18, 1) /* UiEffects */
     , (4500179, 19, 400) /* Value */
     , (4500179, 33, 1) /* Bonded - it stays after death */
     , (4500179, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500179, 11, True) /* IgnoreCollisions */
     , (4500179, 13, True) /* Ethereal */
     , (4500179, 14, True) /* GravityStatus */
     , (4500179, 19, True) /* Attackable */
     , (4500179, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500179, 1, 'Melee Defense Augmentation Gem +100') /* Name */
     , (4500179, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500179, 16, 'With each Melee Defense augmentation, you defend better against melee attacks. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500179, 20, 'Melee Defense Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500179, 1, 0x02000179) /* Setup */
     , (4500179, 3, 0x20000014) /* SoundTable */
     , (4500179, 8, 0x060013C7) /* Icon */
     , (4500179, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500179, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500180;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500180, 'lum4500180-augmissiledefense100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500180, 1, 2048) /* ItemType - Gem */
     , (4500180, 5, 0) /* EncumbranceVal */
     , (4500180, 11, 1000) /* MaxStackSize */
     , (4500180, 12, 1) /* StackSize */
     , (4500180, 13, 0) /* StackUnitEncumbrance */
     , (4500180, 15, 400) /* StackUnitValue */
     , (4500180, 16, 8) /* ItemUseable - Contained */
     , (4500180, 18, 1) /* UiEffects */
     , (4500180, 19, 400) /* Value */
     , (4500180, 33, 1) /* Bonded - it stays after death */
     , (4500180, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500180, 11, True) /* IgnoreCollisions */
     , (4500180, 13, True) /* Ethereal */
     , (4500180, 14, True) /* GravityStatus */
     , (4500180, 19, True) /* Attackable */
     , (4500180, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500180, 1, 'Missile Defense Augmentation Gem +100') /* Name */
     , (4500180, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500180, 16, 'With each Missile Defense augmentation, you defend better against missiles. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500180, 20, 'Missile Defense Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500180, 1, 0x02000179) /* Setup */
     , (4500180, 3, 0x20000014) /* SoundTable */
     , (4500180, 8, 0x060013CD) /* Icon */
     , (4500180, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500180, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500181;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500181, 'lum4500181-augmagicdefense100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500181, 1, 2048) /* ItemType - Gem */
     , (4500181, 5, 0) /* EncumbranceVal */
     , (4500181, 11, 1000) /* MaxStackSize */
     , (4500181, 12, 1) /* StackSize */
     , (4500181, 13, 0) /* StackUnitEncumbrance */
     , (4500181, 15, 400) /* StackUnitValue */
     , (4500181, 16, 8) /* ItemUseable - Contained */
     , (4500181, 18, 1) /* UiEffects */
     , (4500181, 19, 400) /* Value */
     , (4500181, 33, 1) /* Bonded - it stays after death */
     , (4500181, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500181, 11, True) /* IgnoreCollisions */
     , (4500181, 13, True) /* Ethereal */
     , (4500181, 14, True) /* GravityStatus */
     , (4500181, 19, True) /* Attackable */
     , (4500181, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500181, 1, 'Magic Defense Augmentation Gem +100') /* Name */
     , (4500181, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500181, 16, 'With each Magic Defense augmentation, you defend better against magic. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500181, 20, 'Magic Defense Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500181, 1, 0x02000179) /* Setup */
     , (4500181, 3, 0x20000014) /* SoundTable */
     , (4500181, 8, 0x06007478) /* Icon */
     , (4500181, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500181, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500182;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500182, 'lum4500182-augduration100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500182, 1, 2048) /* ItemType - Gem */
     , (4500182, 5, 0) /* EncumbranceVal */
     , (4500182, 11, 1000) /* MaxStackSize */
     , (4500182, 12, 1) /* StackSize */
     , (4500182, 13, 0) /* StackUnitEncumbrance */
     , (4500182, 15, 200) /* StackUnitValue */
     , (4500182, 16, 8) /* ItemUseable - Contained */
     , (4500182, 18, 1) /* UiEffects */
     , (4500182, 19, 200) /* Value */
     , (4500182, 33, 1) /* Bonded - it stays after death */
     , (4500182, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500182, 11, True) /* IgnoreCollisions */
     , (4500182, 13, True) /* Ethereal */
     , (4500182, 14, True) /* GravityStatus */
     , (4500182, 19, True) /* Attackable */
     , (4500182, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500182, 1, 'Duration Augmentation Gem +100') /* Name */
     , (4500182, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500182, 16, 'With each Duration augmentation, your spells last longer. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500182, 20, 'Duration Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500182, 1, 0x02000179) /* Setup */
     , (4500182, 3, 0x20000014) /* SoundTable */
     , (4500182, 8, 0x06003346) /* Icon */
     , (4500182, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500182, 52, 0x060033C4) /* IconUnderlay */;

DELETE FROM `weenie` WHERE `class_Id` = 4500183;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500183, 'lum4500183-augspecialize100', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500183, 1, 2048) /* ItemType - Gem */
     , (4500183, 5, 0) /* EncumbranceVal */
     , (4500183, 11, 1000) /* MaxStackSize */
     , (4500183, 12, 1) /* StackSize */
     , (4500183, 13, 0) /* StackUnitEncumbrance */
     , (4500183, 15, 2500) /* StackUnitValue */
     , (4500183, 16, 8) /* ItemUseable - Contained */
     , (4500183, 18, 1) /* UiEffects */
     , (4500183, 19, 2500) /* Value */
     , (4500183, 33, 1) /* Bonded - it stays after death */
     , (4500183, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500183, 11, True) /* IgnoreCollisions */
     , (4500183, 13, True) /* Ethereal */
     , (4500183, 14, True) /* GravityStatus */
     , (4500183, 19, True) /* Attackable */
     , (4500183, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500183, 1, 'Specialization Augmentation Gem +100') /* Name */
     , (4500183, 14, 'Use this gem to raise the augmentation by 100. It shows what that costs, and asks first.') /* Use */
     , (4500183, 16, 'With each Specialization augmentation, you can specialize more skills. Each one also takes luminance, and the more you have, the more the next one costs. Type /aug to see all of yours.') /* LongDesc */
     , (4500183, 20, 'Specialization Augmentation Gems +100') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500183, 1, 0x02000179) /* Setup */
     , (4500183, 3, 0x20000014) /* SoundTable */
     , (4500183, 8, 0x06002D32) /* Icon */
     , (4500183, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500183, 52, 0x060033C4) /* IconUnderlay */;
