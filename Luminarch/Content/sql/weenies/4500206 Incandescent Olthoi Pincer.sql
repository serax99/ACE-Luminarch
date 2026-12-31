-- Luminarch: the trophy of Incandescent Ancient Empyrean Grotto. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500206;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500206, 'lum4500206-incandescentpincer', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500206, 1, 128)
     , (4500206, 5, 100)
     , (4500206, 16, 1)
     , (4500206, 19, 0)
     , (4500206, 33, 1)
     , (4500206, 93, 1044)
     , (4500206, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500206, 22, True)
     , (4500206, 23, True)
     , (4500206, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500206, 45001, 1250);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500206, 1, 'Incandescent Olthoi Pincer')
     , (4500206, 16, 'A pincer from an Incandescent Olthoi. Behdo Yii at 40.8N, 83.3W in Redspire wants to have it.')
     , (4500206, 33, 'LumIncandescentPincerPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500206, 1, 33554817)
     , (4500206, 3, 536870932)
     , (4500206, 8, 100672037)
     , (4500206, 22, 872415275);
