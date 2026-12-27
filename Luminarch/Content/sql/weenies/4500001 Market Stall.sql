-- Luminarch: marketplace. One piece of the stalls in ACE's marketplace (016C): a post with a low wall. A stall there is made of several.
-- The middle of the model is at its height, so it must be 1.4 above the floor. It has no gravity, and stays where it is put.
DELETE FROM `weenie` WHERE `class_Id` = 4500001;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500001, 'lum4500001-marketstall', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500001,   1,        128) /* ItemType - Misc */
     , (4500001,  16,          1) /* ItemUseable - No */
     , (4500001,  93,          8) /* PhysicsState - ReportCollisions */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500001,   1, True ) /* Stuck */
     , (4500001,  12, True ) /* ReportCollisions */
     , (4500001,  13, False) /* Ethereal */
     , (4500001,  14, False) /* GravityStatus */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500001,   1, 'Market Stall') /* Name */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500001,   1,   33554880) /* Setup - 0x020001C0 */
     , (4500001,   8,  100668111) /* Icon - the one of a bench */;
