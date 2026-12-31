-- Luminarch: the trophy of Sunforged Tusker Cavern. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500207;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500207, 'lum4500207-sunforgedtusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500207, 1, 128)
     , (4500207, 5, 100)
     , (4500207, 16, 1)
     , (4500207, 19, 0)
     , (4500207, 33, 1)
     , (4500207, 93, 1044)
     , (4500207, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500207, 22, True)
     , (4500207, 23, True)
     , (4500207, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500207, 45001, 1875);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500207, 1, 'Sunforged Tusker Tusk')
     , (4500207, 16, 'A tusk from a Sunforged Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500207, 33, 'LumSunforgedTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500207, 1, 33557838)
     , (4500207, 3, 536870932)
     , (4500207, 8, 100673056)
     , (4500207, 22, 872415275);
