using System.IO;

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

        public string Name => _directoryInfo.Name;

        public string FullPath => _directoryInfo.FullName;

        public DirectoryEntityInfo? Parent => _directoryInfo.Parent is not null ? new DirectoryEntityInfo ( _directoryInfo.Parent.FullName ) : null;

        public bool Exists => _directoryInfo.Exists;

        public DirectoryEntityInfo MoveTo ( string destDirPath , string destDirName = "" )
        {
            string destPath = string.IsNullOrEmpty ( destDirName )
                ? Path.Combine ( destDirPath , Name )
                : Path.Combine ( destDirPath , destDirName );

            _directoryInfo.MoveTo ( destPath );
            return new DirectoryEntityInfo ( destPath );
        }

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

        public void Delete ( bool recursive = false ) => _directoryInfo.Delete ( recursive );

        public DirectoryInfo ToDirectoryInfo () => _directoryInfo;

        public static implicit operator DirectoryEntityInfo ( DirectoryInfo directoryInfo ) => new DirectoryEntityInfo ( directoryInfo.FullName );

        public override string ToString ()
        {
            return _directoryInfo.ToString ();
        }
    }
}
