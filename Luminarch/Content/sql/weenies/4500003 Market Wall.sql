-- Luminarch: marketplace. A low wall of planks, 2.3 long. It is solid, as its model has a shape for collisions.
-- The model is 1.38 high. With its middle 0.34 above the floor, 1.03 of it can be seen, as with the walls in ACE's marketplace.
-- The setup is the one of a post with a wall (4500001), as it has one part and is solid. That part is replaced by a wall without a post, and its wood by planks that are sharp at this size.
DELETE FROM `weenie` WHERE `class_Id` = 4500003;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500003, 'lum4500003-marketwall', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500003,   1,        128) /* ItemType - Misc */
     , (4500003,  16,          1) /* ItemUseable - No */
     , (4500003,  93,          8) /* PhysicsState - ReportCollisions */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500003,   1, True ) /* Stuck */
     , (4500003,  12, True ) /* ReportCollisions */
     , (4500003,  13, False) /* Ethereal */
     , (4500003,  14, False) /* GravityStatus */;

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500003,  39,     1.6) /* DefaultScale */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500003,   1, 'Market Wall') /* Name */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500003,   1,   33554880) /* 0x020001C0 */
     , (4500003,   8,  100668111) /* Icon - the one of a bench */;

INSERT INTO `weenie_properties_anim_part` (`object_Id`, `index`, `animation_Id`)
VALUES (4500003, 0, 16779844) /* 0x01000A44 */;

INSERT INTO `weenie_properties_texture_map` (`object_Id`, `index`, `old_Id`, `new_Id`)
VALUES (4500003, 0, 83895947, 83895860) /* 0x0500268B to 0x05002634 */;
