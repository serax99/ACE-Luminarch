/* Luminarch: vault. Removes keepers of vaults that were saved when the server stopped while they were in the world.
   They came back as ordinary vendors that serve everybody. No vault is touched: the items of a vault don't belong to its keeper. */

DELETE `biota` FROM `biota`
INNER JOIN `biota_properties_string` ON `biota_properties_string`.`object_Id` = `biota`.`id` AND `biota_properties_string`.`type` = 1 /* Name */
WHERE `biota`.`weenie_Type` = 12 /* Vendor */
  AND `biota`.`id` >= 0x80000000
  AND `biota_properties_string`.`value` LIKE '%''s Vault Keeper';
