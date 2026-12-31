-- Luminarch: the trophy of Resplendent Olthoi Mound. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500210;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500210, 'lum4500210-resplendentpincer', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500210, 1, 128)
     , (4500210, 5, 100)
     , (4500210, 16, 1)
     , (4500210, 19, 0)
     , (4500210, 33, 1)
     , (4500210, 93, 1044)
     , (4500210, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500210, 22, True)
     , (4500210, 23, True)
     , (4500210, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500210, 45001, 6250);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500210, 1, 'Resplendent Olthoi Pincer')
     , (4500210, 16, 'A pincer from a Resplendent Olthoi. Behdo Yii at 40.8N, 83.3W in Redspire wants to have it.')
     , (4500210, 33, 'LumResplendentPincerPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500210, 1, 33554817)
     , (4500210, 3, 536870932)
     , (4500210, 8, 100672037)
     , (4500210, 22, 872415275);
