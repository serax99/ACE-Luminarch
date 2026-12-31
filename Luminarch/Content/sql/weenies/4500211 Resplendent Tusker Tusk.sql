-- Luminarch: the trophy of Resplendent Tusker Barracks. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500211;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500211, 'lum4500211-resplendenttusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500211, 1, 128)
     , (4500211, 5, 100)
     , (4500211, 16, 1)
     , (4500211, 19, 0)
     , (4500211, 33, 1)
     , (4500211, 93, 1044)
     , (4500211, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500211, 22, True)
     , (4500211, 23, True)
     , (4500211, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500211, 45001, 6250);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500211, 1, 'Resplendent Tusker Tusk')
     , (4500211, 16, 'A tusk from a Resplendent Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500211, 33, 'LumResplendentTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500211, 1, 33557838)
     , (4500211, 3, 536870932)
     , (4500211, 8, 100673056)
     , (4500211, 22, 872415275);
