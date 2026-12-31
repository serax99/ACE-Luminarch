-- Luminarch: the trophy of Gleaming Tusker Lodge. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500203;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500203, 'lum4500203-gleamingtusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500203, 1, 128)
     , (4500203, 5, 100)
     , (4500203, 16, 1)
     , (4500203, 19, 0)
     , (4500203, 33, 1)
     , (4500203, 93, 1044)
     , (4500203, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500203, 22, True)
     , (4500203, 23, True)
     , (4500203, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500203, 45001, 375);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500203, 1, 'Gleaming Tusker Tusk')
     , (4500203, 16, 'A tusk from a Gleaming Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500203, 33, 'LumGleamingTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500203, 1, 33557838)
     , (4500203, 3, 536870932)
     , (4500203, 8, 100673056)
     , (4500203, 22, 872415275);
