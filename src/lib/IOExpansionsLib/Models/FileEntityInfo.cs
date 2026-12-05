using System;
using System.IO;

namespace IOExpansionsLib.Models
{
    /// <summary>
    /// ファイル情報を表すクラスです。
    /// </summary>
    /// <remarks>
    /// System.IO.FileEntityInfo は sealed のため継承できません。
    /// そのため、内部で保持して同様の機能を委譲します。
    /// </remarks>
    public class FileEntityInfo
    {
        /// <summary>
        /// 内部で保持する System.IO.FileEntityInfo です。
        /// </summary>
        private readonly FileInfo _fileInfo;

        /// <summary>
        /// 指定したパスのファイル情報を初期化します。
        /// </summary>
        /// <param name="filePath">ファイルパス</param>
        public FileEntityInfo ( string filePath )
        {
            _fileInfo = new FileInfo ( filePath );
        }

        /// <summary>
        /// ファイル名を取得します。
        /// </summary>
        public string Name => _fileInfo.Name;

        /// <summary>
        /// 拡張子を除いたファイル名を取得します。
        /// </summary>
        public string FileNameWithoutExtension => Path.GetFileNameWithoutExtension ( _fileInfo.Name );

        /// <summary>
        /// フルパスを取得します。
        /// </summary>
        public string FullName => _fileInfo.FullName;

        /// <summary>
        /// 拡張子を取得します。
        /// </summary>
        public string Extension => _fileInfo.Extension;

        /// <summary>
        /// ディレクトリ情報を取得します。
        /// </summary>
        public DirectoryInfo? Directory => _fileInfo.Directory;

        /// <summary>
        /// 親ディレクトリのフルパスを取得します。
        /// </summary>
        public string? DirectoryName => _fileInfo.DirectoryName;

        /// <summary>
        /// ファイルが存在するかを取得します。
        /// </summary>
        public bool Exists => _fileInfo.Exists;

        /// <summary>
        /// ファイルサイズ（バイト）を取得します。
        /// </summary>
        public long Length => _fileInfo.Length;

        /// <summary>
        /// 読み取り専用かを取得または設定します。
        /// </summary>
        public bool IsReadOnly
        {
            get => _fileInfo.IsReadOnly;
            set => _fileInfo.IsReadOnly = value;
        }

        /// <summary>
        /// 作成日時を取得または設定します。
        /// </summary>
        public DateTime CreationTime
        {
            get => _fileInfo.CreationTime;
            set => _fileInfo.CreationTime = value;
        }

        /// <summary>
        /// 最終更新日時を取得または設定します。
        /// </summary>
        public DateTime LastWriteTime
        {
            get => _fileInfo.LastWriteTime;
            set => _fileInfo.LastWriteTime = value;
        }

        /// <summary>
        /// ファイルをコピーします。
        /// </summary>
        /// <param name="destDirectoryPath">コピー先ディレクトリのパス</param>
        /// <param name="fileName">コピー先のファイル名（省略時は元のファイル名を使用）</param>
        /// <param name="overwrite">上書きするか</param>
        /// <returns>コピー先のファイル情報</returns>
        public FileEntityInfo CopyTo ( string destDirectoryPath , string fileName = "" , bool overwrite = false )
        {
            string destFilePath = string.IsNullOrEmpty ( fileName )
                ? Path.Combine ( destDirectoryPath , _fileInfo.Name )
                : Path.Combine ( destDirectoryPath , fileName );

            _fileInfo.CopyTo ( destFilePath , overwrite );
            return new FileEntityInfo ( destFilePath );
        }

        /// <summary>
        /// ファイルをコピーします。コピー先に同名のファイルが存在する場合、タイムスタンプを付与してコピーします。
        /// </summary>
        /// <param name="destDirectoryPath">コピー先ディレクトリのパス</param>
        /// <param name="fileName">コピー先のファイル名（省略時は元のファイル名を使用）</param>
        /// <returns>コピー先のファイル情報</returns>
        public FileEntityInfo CopyWithTimestampIfExistsTo ( string destDirectoryPath , string fileName = "" )
        {
            string destFilePath = string.IsNullOrEmpty ( fileName )
                ? Path.Combine ( destDirectoryPath , _fileInfo.Name )
                : Path.Combine ( destDirectoryPath , fileName );

            if ( File.Exists ( destFilePath ) )
            {
                string timestamp = DateTime.Now.ToString ( "yyyyMMdd_HHmmss_fff" );
                string newFileName = $"{Path.GetFileNameWithoutExtension ( _fileInfo.Name )}_{timestamp}{_fileInfo.Extension}";
                destFilePath = Path.Combine ( destDirectoryPath , newFileName );
            }

            _fileInfo.CopyTo ( destFilePath );
            return new FileEntityInfo ( destFilePath );
        }

        /// <summary>
        /// ファイルを移動します。
        /// </summary>
        /// <param name="destDirectoryPath">移動先パス</param>
        /// <param name="fileName">移動先のファイル名（省略時は元のファイル名を使用）</param>
        /// <param name="overwrite">上書きするか</param>
        public FileEntityInfo MoveTo ( string destDirectoryPath , string fileName = "" , bool overwrite = false )
        {
            string destFilePath = string.IsNullOrEmpty ( fileName )
                ? Path.Combine ( destDirectoryPath , _fileInfo.Name )
                : Path.Combine ( destDirectoryPath , fileName );

            _fileInfo.MoveTo ( destFilePath , overwrite );
            return new FileEntityInfo ( destFilePath );
        }

        /// <summary>
        /// ファイルを移動します。移動先に同名のファイルが存在する場合、タイムスタンプを付与して移動します。
        /// </summary>
        /// <param name="destDirectoryPath">移動先ディレクトリのパス</param>
        /// <param name="fileName">移動先のファイル名（省略時は元のファイル名を使用）</param>
        public FileEntityInfo MoveWithTimestampIfExistsTo ( string destDirectoryPath , string fileName = "" )
        {
            string destFilePath = string.IsNullOrEmpty ( fileName )
                ? Path.Combine ( destDirectoryPath , _fileInfo.Name )
                : Path.Combine ( destDirectoryPath , fileName );

            if ( File.Exists ( destFilePath ) )
            {
                string timestamp = DateTime.Now.ToString ( "yyyyMMdd_HHmmss_fff" );
                string newFileName = $"{Path.GetFileNameWithoutExtension ( _fileInfo.Name )}_{timestamp}{_fileInfo.Extension}";
                destFilePath = Path.Combine ( destDirectoryPath , newFileName );
            }

            _fileInfo.MoveTo ( destFilePath );
            return new FileEntityInfo ( destFilePath );
        }

        /// <summary>
        /// ファイルを削除します。
        /// </summary>
        public void Delete ()
        {
            _fileInfo.Delete ();
        }

        /// <summary>
        /// キャッシュされた情報を更新します。
        /// </summary>
        public void Refresh ()
        {
            _fileInfo.Refresh ();
        }

        /// <summary>
        /// 指定したモードでファイルストリームを開きます。
        /// </summary>
        /// <param name="mode">ファイルモード</param>
        /// <param name="access">アクセス方法</param>
        /// <returns>ファイルストリーム</returns>
        public FileStream Open ( FileMode mode , FileAccess access = FileAccess.ReadWrite )
        {
            return _fileInfo.Open ( mode , access );
        }

        /// <summary>
        /// 内部の FileInfo を取得します。
        /// </summary>
        /// <returns>FileInfo</returns>
        public FileInfo ToSystemFileInfo ()
        {
            return _fileInfo;
        }

        /// <summary>
        /// FileInfo から変換します。
        /// </summary>
        /// <param name="fileInfo">変換元</param>
        public static implicit operator FileEntityInfo ( FileInfo fileInfo )
        {
            return new FileEntityInfo ( fileInfo.FullName );
        }

        /// <inheritdoc />
        public override string ToString ()
        {
            return _fileInfo.ToString ();
        }
    }
}
