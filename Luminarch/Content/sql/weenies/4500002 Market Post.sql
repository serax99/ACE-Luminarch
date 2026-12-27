-- Luminarch: marketplace. A thin post, 0.21 wide and 2.84 high, of carved stone. It is solid.
-- The model shows only the middle 8% of its texture, so that must be a large one.
-- The middle of the model is at its height, so it must be 1.31 above the floor.
DELETE FROM `weenie` WHERE `class_Id` = 4500002;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500002, 'lum4500002-marketpost', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500002,   1,        128) /* ItemType - Misc */
     , (4500002,  16,          1) /* ItemUseable - No */
     , (4500002,  93,          8) /* PhysicsState - ReportCollisions */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500002,   1, True ) /* Stuck */
     , (4500002,  12, True ) /* ReportCollisions */
     , (4500002,  13, False) /* Ethereal */
     , (4500002,  14, False) /* GravityStatus */;

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500002,  39,    1.05) /* DefaultScale */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500002,   1, 'Market Post') /* Name */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500002,   1,   33554994) /* 0x02000232 */
     , (4500002,   8,  100668111) /* Icon - the one of a bench */;

INSERT INTO `weenie_properties_texture_map` (`object_Id`, `index`, `old_Id`, `new_Id`)
VALUES (4500002, 0, 83895952, 83896649) /* 0x05002690 to 0x05002949 */;
