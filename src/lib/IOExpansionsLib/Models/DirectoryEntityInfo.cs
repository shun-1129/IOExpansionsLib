using System.IO;
using static IOExpansionsLib.Commons.Functions;

namespace IOExpansionsLib.Models
{
    /// <summary>
    /// ディレクトリの情報を表すクラスです。
    /// </summary>
    public class DirectoryEntityInfo
    {
        /// <summary>
        /// 内部で保持する System.IO.DirectoryInfo です。
        /// </summary>
        private readonly DirectoryInfo _directoryInfo;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="directoryPath">ディレクトリパス</param>
        public DirectoryEntityInfo ( string directoryPath )　=> _directoryInfo = new DirectoryInfo ( directoryPath );

        /// <summary>
        /// ディレクトリ名を取得します。
        /// </summary>
        public string Name => _directoryInfo.Name;

        /// <summary>
        /// ディレクトリのフルパスを取得します。
        /// </summary>
        public string FullPath => _directoryInfo.FullName;

        /// <summary>
        /// ディレクトリの親ディレクトリ情報を取得します。親ディレクトリが存在しない場合は null を返します。
        /// </summary>
        public DirectoryEntityInfo? Parent => _directoryInfo.Parent is not null ? new DirectoryEntityInfo ( _directoryInfo.Parent.FullName ) : null;

        /// <summary>
        /// ディレクトリが存在するかを取得します。
        /// </summary>
        public bool Exists => _directoryInfo.Exists;

        /// <summary>
        /// ファイル情報のコレクションを取得します。
        /// </summary>
        /// <returns>ファイル情報のコレクション</returns>
        public IEnumerable<FileEntityInfo> GetFiles ()
            => _directoryInfo.GetFiles ().Select ( f => new FileEntityInfo ( f.FullName ) );

        /// <summary>
        /// ファイル情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <returns>ファイル情報のコレクション</returns>
        public IEnumerable<FileEntityInfo> GetFiles ( string searchPattern )
            => _directoryInfo.GetFiles ( searchPattern ).Select ( f => new FileEntityInfo ( f.FullName ) );

        /// <summary>
        /// ファイル情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="searchOption">検索オプション</param>
        /// <returns>ファイル情報のコレクション</returns>
        public IEnumerable<FileEntityInfo> GetFiles ( string searchPattern , SearchOption searchOption )
            => _directoryInfo.GetFiles ( searchPattern , searchOption ).Select ( f => new FileEntityInfo ( f.FullName ) );

        /// <summary>
        /// ファイル情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="enumerationOptions">列挙オプション</param>
        /// <returns>ファイル情報のコレクション</returns>
        public IEnumerable<FileEntityInfo> GetFiles ( string searchPattern , EnumerationOptions enumerationOptions )
            => _directoryInfo.GetFiles ( searchPattern , enumerationOptions ).Select ( f => new FileEntityInfo ( f.FullName ) );

        /// <summary>
        /// ディレクトリ情報のコレクションを取得します。
        /// </summary>
        /// <returns>ディレクトリ情報のコレクション</returns>
        public IEnumerable<DirectoryEntityInfo> GetDirectories ()
            => _directoryInfo.GetDirectories ().Select ( d => new DirectoryEntityInfo ( d.FullName ) );

        /// <summary>
        /// ディレクトリ情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <returns>ディレクトリ情報のコレクション</returns>
        public IEnumerable<DirectoryEntityInfo> GetDirectories ( string searchPattern )
            => _directoryInfo.GetDirectories ( searchPattern ).Select ( d => new DirectoryEntityInfo ( d.FullName ) );

        /// <summary>
        /// ディレクトリ情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="searchOption">検索オプション</param>
        /// <returns>ディレクトリ情報のコレクション</returns>
        public IEnumerable<DirectoryEntityInfo> GetDirectories ( string searchPattern , SearchOption searchOption )
            => _directoryInfo.GetDirectories ( searchPattern , searchOption ).Select ( d => new DirectoryEntityInfo ( d.FullName ) );

        /// <summary>
        /// ディレクトリ情報のコレクションを取得します。
        /// </summary>
        /// <param name="searchPattern">検索パターン</param>
        /// <param name="enumerationOptions">列挙オプション</param>
        /// <returns>ディレクトリ情報のコレクション</returns>
        public IEnumerable<DirectoryEntityInfo> GetDirectories ( string searchPattern , EnumerationOptions enumerationOptions )
            => _directoryInfo.GetDirectories ( searchPattern , enumerationOptions ).Select ( d => new DirectoryEntityInfo ( d.FullName ) );

        /// <summary>
        /// ディレクトリを指定したパスに移動します。
        /// </summary>
        /// <remarks>
        /// ディレクトリを指定したパスに移動します。<br/>
        /// 移動先のディレクトリ名を指定しない場合は、元のディレクトリ名が使用されます。
        /// </remarks>
        /// <param name="destDirPath">移動先のディレクトリのパス</param>
        /// <param name="destDirName">移動先のディレクトリ名（省略可能）</param>
        /// <returns>移動後のディレクトリ情報</returns>
        public DirectoryEntityInfo MoveTo ( string destDirPath , string destDirName = "" )
        {
            string destPath = string.IsNullOrEmpty ( destDirName )
                ? Path.Combine ( destDirPath , Name )
                : Path.Combine ( destDirPath , destDirName );

            _directoryInfo.MoveTo ( destPath );
            return new DirectoryEntityInfo ( destPath );
        }

        /// <summary>
        /// ディレクトリを指定したパスに移動します。
        /// </summary>
        /// <remarks>
        /// ディレクトリを指定したパスに移動します。<br/>
        /// 移動先に同名のディレクトリが存在する場合、タイムスタンプを付与して移動します。
        /// </remarks>
        /// <param name="destDirPath">移動先のディレクトリのパス</param>
        /// <param name="destDirName">移動先のディレクトリ名（省略可能）</param>
        /// <returns>移動後のディレクトリ情報</returns>
        public DirectoryEntityInfo MoveWithTimestampIfExistsTo ( string destDirPath , string destDirName = "" )
        {
            string destPath = string.IsNullOrEmpty ( destDirName )
                ? Path.Combine ( destDirPath , Name )
                : Path.Combine ( destDirPath , destDirName );

            if ( Directory.Exists ( destPath ) )
            {
                string timestamp = DateTime.Now.ToString ( "yyyyMMdd_HHmmss_fff" );
                string newDestPath = $"{destPath}_{timestamp}";
                _directoryInfo.MoveTo ( newDestPath );
                return new DirectoryEntityInfo ( newDestPath );
            }
            else
            {
                _directoryInfo.MoveTo ( destPath );
                return new DirectoryEntityInfo ( destPath );
            }
        }

        /// <summary>
        /// ディレクトリを指定したパスにコピーします。
        /// </summary>
        /// <param name="destDirPath">コピー先のディレクトリのパス</param>
        /// <param name="destDirName">コピー先のディレクトリ名（省略可能）</param>
        /// <exception cref="DirectoryNotFoundException">ディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なディレクトリ名が指定された場合にスローされます。</exception>
        /// <exception cref="IOException">コピー先のディレクトリが既に存在する場合にスローされます。</exception>
        public DirectoryEntityInfo CopyTo ( string destDirPath , string destDirName = "" )
        {
            string destPath = string.IsNullOrEmpty ( destDirName )
                ? Path.Combine ( destDirPath , Name )
                : Path.Combine ( destDirPath , destDirName );

            // コピー前の検証
            if ( !_directoryInfo.Exists )
            {
                throw new DirectoryNotFoundException ( $"source directory '{FullPath}' does not exist." );
            }

            // コピー先のディレクトリが存在するかを確認
            if ( !Directory.Exists ( destDirPath ) )
            {
                throw new DirectoryNotFoundException ( $"destination directory '{destDirPath}' does not exist." );
            }

            // コピー先のディレクトリ名が有効かどうかを確認
            if ( !IsValidName ( !string.IsNullOrEmpty ( destDirName ) ? destDirName : Name ) )
            {
                throw new ArgumentException ( $"Invalid directory name '{destDirName}'." );
            }

            // コピー先のディレクトリが既に存在するかを確認
            if ( Directory.Exists ( destPath ) )
            {
                throw new IOException ( $"destination directory '{destPath}' already exists." );
            }

            // ディレクトリを再帰的にコピー
            CopyDirectoryRecursively ( this , destPath );
            return new DirectoryEntityInfo ( destPath );
        }

        /// <summary>
        /// ディレクトリを指定したパスにコピーします。
        /// </summary>
        /// <remarks>
        /// ディレクトリを指定したパスにコピーします。<br/>
        /// コピー先に同名のディレクトリが存在する場合、タイムスタンプを付与してコピーします。
        /// </remarks>
        /// <param name="destDirPath">コピー先のディレクトリのパス</param>
        /// <param name="destDirName">コピー先のディレクトリ名（省略可能）</param>
        /// <exception cref="DirectoryNotFoundException">ディレクトリが存在しない場合にスローされます。</exception>
        /// <exception cref="ArgumentException">無効なディレクトリ名が指定された場合にスローされます。</exception>
        public DirectoryEntityInfo CopyWithTimestampIfExistsTo ( string destDirPath , string destDirName = "" )
        {
            string destPath = string.IsNullOrEmpty ( destDirName )
                ? Path.Combine ( destDirPath , Name )
                : Path.Combine ( destDirPath , destDirName );

            // コピー前の検証
            if ( !_directoryInfo.Exists )
            {
                throw new DirectoryNotFoundException ( $"source directory '{FullPath}' does not exist." );
            }

            // コピー先のディレクトリが存在するかを確認
            if ( !Directory.Exists ( destDirPath ) )
            {
                throw new DirectoryNotFoundException ( $"destination directory '{destDirPath}' does not exist." );
            }

            // コピー先のディレクトリ名が有効かどうかを確認
            if ( !IsValidName ( !string.IsNullOrEmpty ( destDirName ) ? destDirName : Name ) )
            {
                throw new ArgumentException ( $"Invalid directory name '{destDirName}'." );
            }

            // コピー先のディレクトリが既に存在する場合、タイムスタンプを付与してコピー
            if ( Directory.Exists ( destPath ) )
            {
                string timestamp = DateTime.Now.ToString ( "yyyyMMdd_HHmmss_fff" );
                string newDestPath = $"{destPath}_{timestamp}";
                CopyDirectoryRecursively ( this , newDestPath );
                return new DirectoryEntityInfo ( newDestPath );
            }
            else
            {
                CopyDirectoryRecursively ( this , destPath );
                return new DirectoryEntityInfo ( destPath );
            }
        }

        /// <summary>
        /// ディレクトリを削除します。
        /// </summary>
        /// <param name="recursive">サブディレクトリとファイルも削除するかどうかを指定します。</param>
        public void Delete ( bool recursive = false ) => _directoryInfo.Delete ( recursive );

        /// <summary>
        /// ディレクトリを作成します。
        /// </summary>
        public void Create () => _directoryInfo.Create ();

        /// <summary>
        /// キャッシュされたディレクトリ情報を更新します。
        /// </summary>
        public void Refresh () => _directoryInfo.Refresh ();

        /// <summary>
        /// ディレクトリ情報を System.IO.DirectoryInfo に変換します。
        /// </summary>
        /// <returns></returns>
        public DirectoryInfo ToDirectoryInfo () => _directoryInfo;

        /// <summary>
        /// System.IO.DirectoryInfo から DirectoryEntityInfo への暗黙的な変換を定義します。
        /// </summary>
        /// <param name="directoryInfo"></param>
        public static implicit operator DirectoryEntityInfo ( DirectoryInfo directoryInfo ) => new DirectoryEntityInfo ( directoryInfo.FullName );

        /// <summary>
        /// ディレクトリ情報の文字列表現を取得します。
        /// </summary>
        /// <returns>ディレクトリ情報の文字列表現</returns>
        public override string ToString ()
        {
            return _directoryInfo.ToString ();
        }

        /// <summary>
        /// ディレクトリを再帰的にコピーします。
        /// </summary>
        /// <param name="srcDirInfo">コピー元のディレクトリ情報</param>
        /// <param name="destDirPath">コピー先のディレクトリパス</param>
        private void CopyDirectoryRecursively ( DirectoryEntityInfo srcDirInfo , string destDirPath )
        {
            Directory.CreateDirectory ( destDirPath );
            IEnumerable<FileEntityInfo> files = srcDirInfo.GetFiles ( "*.*" , SearchOption.TopDirectoryOnly );

            foreach ( FileEntityInfo file in files )
            {
                string destFilePath = Path.Combine ( destDirPath , file.Name );
                file.CopyTo ( destDirPath , overwrite: false );
            }

            IEnumerable<DirectoryEntityInfo> directories = srcDirInfo.GetDirectories ( "*.*" , SearchOption.TopDirectoryOnly );
            foreach ( DirectoryEntityInfo directory in directories )
            {
                string destSubDirPath = Path.Combine ( destDirPath , directory.Name );
                CopyDirectoryRecursively ( directory , destSubDirPath );
            }
        }
    }
}
