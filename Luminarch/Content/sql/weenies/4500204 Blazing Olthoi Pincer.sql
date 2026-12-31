-- Luminarch: the trophy of Blazing Crumbling Empyrean Mansion. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500204;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500204, 'lum4500204-blazingpincer', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500204, 1, 128)
     , (4500204, 5, 100)
     , (4500204, 16, 1)
     , (4500204, 19, 0)
     , (4500204, 33, 1)
     , (4500204, 93, 1044)
     , (4500204, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500204, 22, True)
     , (4500204, 23, True)
     , (4500204, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500204, 45001, 500);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500204, 1, 'Blazing Olthoi Pincer')
     , (4500204, 16, 'A pincer from a Blazing Olthoi. Behdo Yii at 40.8N, 83.3W in Redspire wants to have it.')
     , (4500204, 33, 'LumBlazingPincerPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500204, 1, 33554817)
     , (4500204, 3, 536870932)
     , (4500204, 8, 100672037)
     , (4500204, 22, 872415275);
