-- Luminarch: a random spawn of tier 7: Sunforged Tusker seven times of ten, else another creature of the tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500247;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500247, 'lum4500247-sunforgedtuskerspawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500247, 81, 1)
     , (4500247, 82, 1)
     , (4500247, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500247, 1, True)
     , (4500247, 11, True)
     , (4500247, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500247, 41, 600)
     , (4500247, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500247, 1, 'Sunforged Tusker Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500247, 1, 33555051)
     , (4500247, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500247, 0.7, 4501071, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Sunforged Tusker */)
     , (4500247, 0.85, 4501072, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Sunforged Lugian */)
     , (4500247, 1, 4501073, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Sunforged Mukkir */);
