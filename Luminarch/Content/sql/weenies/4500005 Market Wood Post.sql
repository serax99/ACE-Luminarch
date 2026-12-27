-- Luminarch: marketplace. A thin post, 0.21 wide and 2.84 high, of light wood. It is solid.
-- The model shows only the middle 8% of its texture, so that must be a large one.
-- The middle of the model is at its height, so it must be 1.31 above the floor.
DELETE FROM `weenie` WHERE `class_Id` = 4500005;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500005, 'lum4500005-marketwoodpost', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500005,   1,        128) /* ItemType - Misc */
     , (4500005,  16,          1) /* ItemUseable - No */
     , (4500005,  93,          8) /* PhysicsState - ReportCollisions */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500005,   1, True ) /* Stuck */
     , (4500005,  12, True ) /* ReportCollisions */
     , (4500005,  13, False) /* Ethereal */
     , (4500005,  14, False) /* GravityStatus */;

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500005,  39,    1.05) /* DefaultScale */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500005,   1, 'Market Wood Post') /* Name */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500005,   1,   33554994) /* 0x02000232 */
     , (4500005,   8,  100668111) /* Icon - the one of a bench */;

INSERT INTO `weenie_properties_texture_map` (`object_Id`, `index`, `old_Id`, `new_Id`)
VALUES (4500005, 0, 83895952, 83898088) /* 0x05002690 to 0x05002EE8 */;
