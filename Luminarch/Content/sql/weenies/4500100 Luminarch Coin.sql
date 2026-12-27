-- Luminarch: augmentations. The coin that players buy for MMDs, and pay for augmentation gems with. The value is its price in MMDs. See Luminarch/AUGMENTATIONS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500100;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500100, 'lum4500100-coin', 51, '2026-12-27 00:00:00') /* Stackable */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500100, 1, 128) /* ItemType - Misc */
     , (4500100, 5, 0) /* EncumbranceVal */
     , (4500100, 11, 1000) /* MaxStackSize */
     , (4500100, 12, 1) /* StackSize */
     , (4500100, 13, 0) /* StackUnitEncumbrance */
     , (4500100, 15, 4) /* StackUnitValue */
     , (4500100, 16, 1) /* ItemUseable - No */
     , (4500100, 18, 0) /* UiEffects */
     , (4500100, 19, 4) /* Value */
     , (4500100, 33, 1) /* Bonded - it stays after death */
     , (4500100, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500100, 11, True) /* IgnoreCollisions */
     , (4500100, 13, True) /* Ethereal */
     , (4500100, 14, True) /* GravityStatus */
     , (4500100, 19, True) /* Attackable */
     , (4500100, 69, False) /* IsSellable */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500100, 1, 'Luminarch Coin') /* Name */
     , (4500100, 16, 'A heavy golden coin. Some traders take nothing else. It can be kept in the bank.') /* LongDesc */
     , (4500100, 20, 'Luminarch Coins') /* PluralName */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500100, 1, 0x02000179) /* Setup */
     , (4500100, 3, 0x20000014) /* SoundTable */
     , (4500100, 8, 0x06003338) /* Icon */
     , (4500100, 22, 0x3400002B) /* PhysicsEffectTable */;
