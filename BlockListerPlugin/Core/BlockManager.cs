using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices; // Para Application
using Autodesk.AutoCAD.Windows.Data; // Para CMLContentSearchPreviews
using System.Collections.Generic;
using System.Linq; // Para Count()
using System.Drawing; // Para System.Drawing.Bitmap (aunque ahora menos usado directamente)
using System.Drawing.Imaging; // Para ImageFormat (aunque ahora menos usado directamente)
using System.IO; // Para MemoryStream (aunque ahora menos usado directamente)
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media; // Para ImageSource
using System.Windows.Media.Imaging; // Para BitmapImage, BitmapCacheOption

namespace BlockListerPlugin.Core
{
    public class BlockManager
    {
        public List<BlockInfo> GetBlockCounts(Database db)
        {
            var blockList = new List<BlockInfo>();
            if (db == null) return blockList;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable? bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                if (bt == null) return blockList;

                foreach (ObjectId btrId in bt)
                {
                    BlockTableRecord? btr = tr.GetObject(btrId, OpenMode.ForRead) as BlockTableRecord;

                    if (btr != null)
                    {
                        // Aplicar filtros según el plan:
                        if (btr.Name.StartsWith("*") ||
                            btr.IsFromExternalReference ||
                            btr.IsLayout ||
                            btr.IsAnonymous)
                        {
                            continue; // Saltar este bloque
                        }

                        ObjectIdCollection blockReferenceIds = btr.GetBlockReferenceIds(true, false);
                        int count = blockReferenceIds.Count;

                        if (!string.IsNullOrEmpty(btr.Name)) // Asegurarse de que tiene nombre
                        {
                            ImageSource? iconImage = null;
                            bool btrHasPreviewIconProperty = btr.HasPreviewIcon; // Almacenar para el log

                            try
                            {
                                // Intentar con CMLContentSearchPreviews.GetBlockTRThumbnail primero
                                iconImage = CMLContentSearchPreviews.GetBlockTRThumbnail(btr);
                                iconImage?.Freeze();
                            }
                            catch (System.Exception /*ex*/) // ex no se usa, advertencia CS0168
                            {
                                // Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[ERROR] Icono para {btr.Name} (usando GetBlockTRThumbnail): {ex.Message}");
                                iconImage = null;
                            }
                            
                            // Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[DEBUG] Bloque: {btr.Name}, BTR.HasPreviewIcon: {btrHasPreviewIconProperty}, IconImage (GetBlockTRThumbnail) es null: {(iconImage == null)}");
                            blockList.Add(new BlockInfo { Name = btr.Name, Count = count, IconImageSource = iconImage });
                        }
                    }
                }
                tr.Commit();
            }
            return blockList;
        }
    }
}