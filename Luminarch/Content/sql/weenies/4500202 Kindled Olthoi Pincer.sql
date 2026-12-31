-- Luminarch: the trophy of Kindled Dark Lair. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500202;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500202, 'lum4500202-kindledpincer', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500202, 1, 128)
     , (4500202, 5, 100)
     , (4500202, 16, 1)
     , (4500202, 19, 0)
     , (4500202, 33, 1)
     , (4500202, 93, 1044)
     , (4500202, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500202, 22, True)
     , (4500202, 23, True)
     , (4500202, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500202, 45001, 250);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500202, 1, 'Kindled Olthoi Pincer')
     , (4500202, 16, 'A pincer from a Kindled Olthoi. Behdo Yii at 40.8N, 83.3W in Redspire wants to have it.')
     , (4500202, 33, 'LumKindledPincerPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500202, 1, 33554817)
     , (4500202, 3, 536870932)
     , (4500202, 8, 100672037)
     , (4500202, 22, 872415275);
