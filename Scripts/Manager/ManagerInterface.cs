namespace Utility
{
    /// <summary>
    /// 管理器接口
    /// </summary>
    public interface ManagerInterface
    {
        /// <summary>
        /// 初始化管理器
        /// </summary>
        public void Init();

        /// <summary>
        /// Unity Update生命周期
        /// </summary>
        public void Update();
        
        /// <summary>
        /// Unity LateUpdate生命周期
        /// </summary>
        public void LateUpdate();

        /// <summary>
        /// 销毁管理器
        /// </summary>
        public void Dispose();
    }
}