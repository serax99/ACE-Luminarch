-- Luminarch: leech. Serpentine had no use in the original game. See Luminarch/TINKERING.md
DELETE FROM `weenie` WHERE `class_Id` = 21075;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (21075, 'materialserpentine', 44, '2027-01-02 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (21075, 1, 1073741824)
     , (21075, 3, 4)
     , (21075, 5, 100)
     , (21075, 8, 100)
     , (21075, 9, 0)
     , (21075, 11, 1)
     , (21075, 12, 1)
     , (21075, 13, 100)
     , (21075, 14, 100)
     , (21075, 15, 10)
     , (21075, 16, 524296)
     , (21075, 19, 10)
     , (21075, 33, 1)
     , (21075, 91, 100)
     , (21075, 93, 1044)
     , (21075, 94, 33025)
     , (21075, 131, 71)
     , (21075, 150, 103)
     , (21075, 151, 9);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (21075, 22, True)
     , (21075, 23, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (21075, 1, 'Salvaged Serpentine')
     , (21075, 14, 'Apply a full bag of this material to a treasure-generated weapon or magic-casting implement to give it Leech: some of the damage it does to monsters heals you. How much depends on whether your Healing skill is untrained, trained or specialized.')
     , (21075, 15, 'A brick of serpentine material salvaged from old items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (21075, 1, 33554817)
     , (21075, 3, 536870932)
     , (21075, 6, 67111919)
     , (21075, 7, 268436430)
     , (21075, 8, 100667436)
     , (21075, 22, 872415275)
     , (21075, 50, 100673299);
