using IOExpansionsLib.Models;
using static IOExpansionsLib.Commons.Constants;
using static IOExpansionsLib.Commons.Functions;

namespace IOExpansionsLib.IO
{
    /// <summary>
    /// ファイル操作に関するユーティリティクラスです。
    /// </summary>
    public static class FileUtility
    {
        #region ファイル取得
        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path )
        {
            return Directory
                .GetFiles ( path , "*" , SearchOption.TopDirectoryOnly )
                .Select ( file => new FileEntityInfo ( file ) );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="sortPattern">並び替えパターン</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , SortOrderPattern sortPattern = SortOrderPattern.None )
        {
            IEnumerable<FileEntityInfo> files = GetFiles ( path );
            return SortFiles ( files , sortPattern );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchPattern">検索パターン</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , string searchPattern )
        {
            return Directory
                .GetFiles ( path , NormalizeSearchPattern ( searchPattern ) , SearchOption.TopDirectoryOnly )
                .Select ( file => new FileEntityInfo ( file ) );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="sortPattern">並び替えパターン</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , string searchPattern , SortOrderPattern sortPattern = SortOrderPattern.None )
        {
            IEnumerable<FileEntityInfo> files = GetFiles ( path , searchPattern );
            return SortFiles ( files , sortPattern );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchOption">検索オプション</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , SearchOption searchOption )
        {
            return Directory
                .GetFiles ( path , "*" , searchOption )
                .Select ( file => new FileEntityInfo ( file ) );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchOption">検索オプション</param>
        /// <param name="sortPattern">並び替えパターン</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , SearchOption searchOption , SortOrderPattern sortPattern = SortOrderPattern.None )
        {
            IEnumerable<FileEntityInfo> files = GetFiles ( path , searchOption );
            return SortFiles ( files , sortPattern );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="searchOption">検索オプション</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , string searchPattern , SearchOption searchOption )
        {
            return Directory
                .GetFiles ( path , NormalizeSearchPattern ( searchPattern ) , searchOption )
                .Select ( file => new FileEntityInfo ( file ) );
        }

        /// <summary>
        /// ファイルを取得する
        /// </summary>
        /// <param name="path">検索するディレクトリのパス</param>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="searchOption">検索オプション</param>
        /// <param name="sortPattern">並び替えパターン</param>
        /// <returns>ファイルのコレクション</returns>
        public static IEnumerable<FileEntityInfo> GetFiles ( string path , string searchPattern , SearchOption searchOption , SortOrderPattern sortPattern = SortOrderPattern.None )
        {
            IEnumerable<FileEntityInfo> files = GetFiles ( path , searchPattern , searchOption );
            return SortFiles ( files , sortPattern );
        }

        /// <summary>
        /// ファイルコレクションを並び替える
        /// </summary>
        /// <param name="files">ファイルのコレクション</param>
        /// <param name="sortPattern">並び替えパターン</param>
        /// <returns>並び替え後のファイルコレクション</returns>
        private static IEnumerable<FileEntityInfo> SortFiles ( IEnumerable<FileEntityInfo> files , SortOrderPattern sortPattern )
        {
            return sortPattern switch
            {
                SortOrderPattern.Ascending => files.OrderBy ( file => file.Name , StringComparer.Ordinal ),
                SortOrderPattern.Descending => files.OrderByDescending ( file => file.Name , StringComparer.Ordinal ),
                SortOrderPattern.PathDepthAscending => files.OrderBy ( file => GetPathDepth ( file.FullName ) ),
                SortOrderPattern.PathDepthDescending => files.OrderByDescending ( file => GetPathDepth ( file.FullName ) ),
                _ => files
            };
        }
        #endregion

        #region ファイル移動
        /// <summary>
        /// ファイルを移動する
        /// </summary>
        /// <remarks>
        /// ファイルが存在する場合は上書きされず、移動は失敗します。<br/>
        /// 上書きを許可する場合は、isOverwrite パラメータを true に設定してください。
        /// </remarks>
        /// <param name="sourceFile">移動するファイルの情報</param>
        /// <param name="destinationPath">移動先のディレクトリパス</param>
        /// <param name="isOverwrite">既存のファイルを上書きするかどうか</param>
        /// <exception cref="FileNotFoundException">コピー元のファイルが存在しない場合にスローされます。</exception>
        /// <exception cref="DirectoryNotFoundException">コピー先のディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なファイル名の場合にスローされます。</exception>
        /// <exception cref="IOException">コピー先のファイルが既に存在する場合にスローされます。</exception>
        public static void Move ( FileEntityInfo sourceFile , string destinationPath , bool isOverwrite = false )
        {
            if ( !File.Exists ( sourceFile.FullName ) )
            {
                throw new FileNotFoundException ( $"Source file '{sourceFile.FullName}' does not exist." );
            }

            if ( !Directory.Exists ( destinationPath ) )
            {
                throw new DirectoryNotFoundException ( $"Destination directory '{destinationPath}' does not exist." );
            }

            if ( !IsValidName ( sourceFile.Name ) )
            {
                throw new ArgumentException ( $"Invalid file name '{sourceFile.Name}'." );
            }

            string destinationFilePath = Path.Combine ( destinationPath , sourceFile.Name );

            if ( File.Exists ( destinationFilePath ) && !isOverwrite )
            {
                throw new IOException ( $"Destination file '{destinationFilePath}' already exists." );
            }

            File.Move ( sourceFile.FullName , destinationFilePath , isOverwrite );
        }

        /// <summary>
        /// ファイルを移動する（ジェネリック版）
        /// </summary>
        /// <typeparam name="T">移動するファイルエンティティの型</typeparam>
        /// <param name="sourceFile">移動するファイルの情報</param>
        /// <param name="destinationPath">移動先のディレクトリパス</param>
        /// <param name="isOverwrite">既存のファイルを上書きするかどうか</param>
        public static void Move<T> ( T sourceFile , string destinationPath , bool isOverwrite = false ) where T : FileEntityInfo , new ()
        {
            FileEntityInfo fileEntityInfo = new FileEntityInfo ( sourceFile.FullName );
            Move ( fileEntityInfo , destinationPath , isOverwrite );
        }

        /// <summary>
        /// ファイルを移動する（既存のファイルが存在する場合はタイムスタンプを付加して移動）
        /// </summary>
        /// <param name="sourceFile">移動するファイルの情報</param>
        /// <param name="destinationPath">移動先のディレクトリパス</param>
        /// <exception cref="FileNotFoundException">コピー元のファイルが存在しない場合にスローされます。</exception>
        /// <exception cref="DirectoryNotFoundException">コピー先のディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なファイル名の場合にスローされます。</exception>
        public static void MoveWithTimestampIfExists ( FileEntityInfo sourceFile , string destinationPath )
        {
            if ( !File.Exists ( sourceFile.FullName ) )
            {
                throw new FileNotFoundException ( $"Source file '{sourceFile.FullName}' does not exist." );
            }

            if ( !Directory.Exists ( destinationPath ) )
            {
                throw new DirectoryNotFoundException ( $"Destination directory '{destinationPath}' does not exist." );
            }

            string destinationFilePath = Path.Combine ( destinationPath , sourceFile.Name );

            if ( !IsValidName ( sourceFile.Name ) )
            {
                throw new ArgumentException ( $"Invalid file name '{sourceFile.Name}'." );
            }

            if ( !File.Exists ( destinationFilePath ) )
            {
                File.Move ( sourceFile.FullName , destinationFilePath );
                return;
            }

            // ファイルが存在する場合、タイムスタンプを付加して移動
            string timestamp = DateTime.Now.ToString ( "yyyyMMddHHmmssfff" );
            string newFileName = $"{sourceFile.FileNameWithoutExtension}_{timestamp}{sourceFile.Extension}";
            string newDestinationFilePath = Path.Combine ( destinationPath , newFileName );

            File.Move ( sourceFile.FullName , newDestinationFilePath );
        }

        /// <summary>
        /// ファイルを移動する（既存のファイルが存在する場合はタイムスタンプを付加して移動、ジェネリック版）
        /// </summary>
        /// <typeparam name="T">移動するファイルエンティティの型</typeparam>
        /// <param name="sourceFile">移動するファイルの情報</param>
        /// <param name="destinationPath">移動先のディレクトリパス</param>
        public static void MoveWithTimestampIfExists<T> ( T sourceFile , string destinationPath ) where T : FileEntityInfo , new ()
        {
            FileEntityInfo fileEntityInfo = new FileEntityInfo ( sourceFile.FullName );
            MoveWithTimestampIfExists ( fileEntityInfo , destinationPath );
        }
        #endregion

        #region ファイルコピー
        /// <summary>
        /// ファイルをコピーする
        /// </summary>
        /// <param name="sourceFile">コピーするファイルの情報</param>
        /// <param name="destinationPath">コピー先のディレクトリパス</param>
        /// <param name="isOverwrite">既存のファイルを上書きするかどうか</param>
        /// <exception cref="FileNotFoundException">コピー元のファイルが存在しない場合にスローされます。</exception>
        /// <exception cref="DirectoryNotFoundException">コピー先のディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なファイル名の場合にスローされます。</exception>
        /// <exception cref="IOException">コピー先のファイルが既に存在する場合にスローされます。</exception>
        public static void Copy ( FileEntityInfo sourceFile , string destinationPath , bool isOverwrite = false )
        {
            if ( !File.Exists ( sourceFile.FullName ) )
            {
                throw new FileNotFoundException ( $"Source file '{sourceFile.FullName}' does not exist." );
            }

            if ( !Directory.Exists ( destinationPath ) )
            {
                throw new DirectoryNotFoundException ( $"Destination directory '{destinationPath}' does not exist." );
            }

            if ( !IsValidName ( sourceFile.Name ) )
            {
                throw new ArgumentException ( $"Invalid file name '{sourceFile.Name}'." );
            }

            string destinationFilePath = Path.Combine ( destinationPath , sourceFile.Name );

            if ( File.Exists ( destinationFilePath ) && !isOverwrite )
            {
                throw new IOException ( $"Destination file '{destinationFilePath}' already exists." );
            }

            File.Copy ( sourceFile.FullName , destinationFilePath , isOverwrite );
        }

        /// <summary>
        /// ファイルをコピーする（ジェネリック版）
        /// </summary>
        /// <typeparam name="T">コピーするファイルエンティティの型</typeparam>
        /// <param name="sourceFile">コピーするファイルの情報</param>
        /// <param name="destinationPath">コピー先のディレクトリパス</param>
        /// <param name="isOverwrite">既存のファイルを上書きするかどうか</param>
        public static void Copy<T> ( T sourceFile , string destinationPath , bool isOverwrite = false ) where T : FileEntityInfo , new ()
        {
            FileEntityInfo fileEntityInfo = new FileEntityInfo ( sourceFile.FullName );
            Copy ( fileEntityInfo , destinationPath , isOverwrite );
        }

        /// <summary>
        /// ファイルをコピーする（既存のファイルが存在する場合はタイムスタンプを付加してコピー）
        /// </summary>
        /// <param name="sourceFile">コピーするファイルの情報</param>
        /// <param name="destinationPath">コピー先のディレクトリパス</param>
        /// <exception cref="FileNotFoundException">コピー元のファイルが存在しない場合にスローされます。</exception>
        /// <exception cref="DirectoryNotFoundException">コピー先のディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なファイル名の場合にスローされます。</exception>
        public static void CopyWithTimestampIfExists ( FileEntityInfo sourceFile , string destinationPath )
        {
            if ( !File.Exists ( sourceFile.FullName ) )
            {
                throw new FileNotFoundException ( $"Source file '{sourceFile.FullName}' does not exist." );
            }

            if ( !Directory.Exists ( destinationPath ) )
            {
                throw new DirectoryNotFoundException ( $"Destination directory '{destinationPath}' does not exist." );
            }

            string destinationFilePath = Path.Combine ( destinationPath , sourceFile.Name );

            if ( !IsValidName ( sourceFile.Name ) )
            {
                throw new ArgumentException ( $"Invalid file name '{sourceFile.Name}'." );
            }

            if ( !File.Exists ( destinationFilePath ) )
            {
                File.Copy ( sourceFile.FullName , destinationFilePath );
                return;
            }

            // ファイルが存在する場合、タイムスタンプを付加してコピー
            string timestamp = DateTime.Now.ToString ( "yyyyMMddHHmmssfff" );
            string newFileName = $"{sourceFile.FileNameWithoutExtension}_{timestamp}{sourceFile.Extension}";
            string newDestinationFilePath = Path.Combine ( destinationPath , newFileName );
            File.Copy ( sourceFile.FullName , newDestinationFilePath );
        }

        /// <summary>
        /// ファイルをコピーする（既存のファイルが存在する場合はタイムスタンプを付加してコピー、ジェネリック版）
        /// </summary>
        /// <typeparam name="T">コピーするファイルエンティティの型</typeparam>
        /// <param name="sourceFile">コピーするファイルの情報</param>
        /// <param name="destinationPath">コピー先のディレクトリパス</param>
        public static void CopyWithTimestampIfExists<T> ( T sourceFile , string destinationPath ) where T : FileEntityInfo , new ()
        {
            FileEntityInfo fileEntityInfo = new FileEntityInfo ( sourceFile.FullName );
            CopyWithTimestampIfExists ( fileEntityInfo , destinationPath );
        }
        #endregion

        #region ファイル削除
        /// <summary>
        /// ファイルを削除する
        /// </summary>
        /// <param name="file">削除するファイルの情報</param>
        /// <exception cref="FileNotFoundException">指定されたファイルが存在しない場合にスローされます。</exception>
        public static void Delete ( FileEntityInfo file )
        {
            if ( !File.Exists ( file.FullName ) )
            {
                throw new FileNotFoundException ( $"File '{file.FullName}' does not exist." );
            }

            File.Delete ( file.FullName );
        }

        /// <summary>
        /// ファイルを削除する（ジェネリック版）
        /// </summary>
        /// <typeparam name="T">削除するファイルエンティティの型</typeparam>
        /// <param name="file">削除するファイルの情報</param>
        /// <exception cref="FileNotFoundException">指定されたファイルが存在しない場合にスローされます。</exception>
        public static void Delete<T> ( T file ) where T : FileEntityInfo , new ()
        {
            if ( !File.Exists ( file.FullName ) )
            {
                throw new FileNotFoundException ( $"File '{file.FullName}' does not exist." );
            }
            File.Delete ( file.FullName );
        }

        /// <summary>
        /// 複数のファイルを削除する
        /// </summary>
        /// <param name="files">削除するファイルの情報のコレクション</param>
        public static void DeleteFiles ( IEnumerable<FileEntityInfo> files )
        {
            foreach ( FileEntityInfo file in files )
            {
                Delete ( file );
            }
        }

        /// <summary>
        /// 複数のファイルを削除する（ジェネリック版）
        /// </summary>
        /// <typeparam name="T">削除するファイルエンティティの型</typeparam>
        /// <param name="files">削除するファイルの情報のコレクション</param>
        public static void DeleteFiles<T> ( IEnumerable<T> files ) where T : FileEntityInfo , new ()
        {
            foreach ( T file in files )
            {
                Delete ( file );
            }
        }
        #endregion
    }
}
