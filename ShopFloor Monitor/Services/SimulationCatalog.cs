using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 模拟场景的静态定义，相当于整条数据链路的“剧本”：
    /// 规定模拟车间里有哪些设备、每台设备有哪些参数，以及每个参数的名称、单位、上下限和小数位等档案信息。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 职责边界：
    /// <list type="bullet">
    /// <item><description>只负责“造设备档案”，不产生任何采样数据；</description></item>
    /// <item><description>不包含计时器、随机数、当前值、状态变化或事件，这些由 <see cref="ISimulationService"/> 的实现负责；</description></item>
    /// <item><description>设计为 <c>internal static class</c>：仅程序集内可见，不能实例化，只提供静态方法。</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// 为什么把设备定义单独放在这里：
    /// 服务类只管“怎么跑数据”，不跟这一堆字面量混在一起；
    /// 以后想换演练场景（例如多两台设备、改量程），只改这个文件即可，不必动服务逻辑。
    /// </para>
    /// <para>
    /// 修改注意事项：
    /// <see cref="Device.Id"/> 和 <see cref="ParameterDef.Name"/> 是后续按字符串匹配的键
    /// （采样记录 <see cref="ParameterSample.DeviceId"/>、<see cref="ParameterSample.ParameterName"/> 必须与此处一字不差），
    /// 上下限和小数位是报警判断与界面显示的依据，修改它们会改变所有判断和显示结果，请谨慎。
    /// </para>
    /// </remarks>
    internal static class SimulationCatalog
    {
        /// <summary>
        /// 创建模拟车间的设备档案列表：3 台设备，每台 3 个参数。
        /// </summary>
        /// <returns>只读的设备档案列表（实际为新建的 <see cref="Device"/> 数组）。</returns>
        /// <remarks>
        /// <para>
        /// 每次调用都会用对象初始化器重新 <c>new</c> 出一批全新的 <see cref="Device"/> 和 <see cref="ParameterDef"/> 对象，
        /// 不复用缓存，因此不同调用方之间不会因为共享同一实例而互相影响。
        /// </para>
        /// <para>
        /// 故意不把结果缓存到 <c>static readonly</c> 字段中，原因同上：
        /// 如果共享同一批对象，任何调用方（包括测试、多个服务实例）的改动都会影响到其他人。
        /// </para>
        /// <para>
        /// 之所以能用 <c>{ }</c> 赋值，是因为 <see cref="Device"/> 和 <see cref="ParameterDef"/> 的属性都是 <c>init</c>，
        /// 只能在对象创建时赋值、创建后不可改，正好适合作为“档案”数据。
        /// </para>
        /// </remarks>
        public static IReadOnlyList<Device> CreateDevices()
        {
            return new Device[]
            {
                // ── 设备 1：数控车床 ─────────────────────────────────────────────
                new Device
                {
                    // 设备唯一标识：后续采样的 DeviceId、事件字典 States 的键都用它来匹配，不能改。
                    Id = "CNC-01",
                    // 界面显示用的中文名称。
                    Name = "数控车床 1 号",
                    // 设备初始状态：模拟开始时假定为“运行中”。
                    State = DeviceState.Running,
                    // 该设备的参数定义表：采样时按 Name 找到对应定义，用限值判断、用小数位格式化。
                    Parameters = new ParameterDef[]
                    {
                        // 主轴温度：°C，20 ~ 90，保留 1 位小数（温度通常需要小数体现趋势）。
                        new ParameterDef { Name = "主轴温度", Unit = "°C",  LowerLimit = 20, UpperLimit = 90,    Decimals = 1 },
                        // 主轴转速：r/min，0 ~ 12000，保留 0 位小数（转速为整数级的量）。
                        new ParameterDef { Name = "主轴转速", Unit = "r/min", LowerLimit = 0,  UpperLimit = 12000, Decimals = 0 },
                        // 振动：mm/s，0 ~ 4.5，保留 2 位小数（振动幅值小，需要更高精度）。
                        new ParameterDef { Name = "振动",     Unit = "mm/s", LowerLimit = 0,  UpperLimit = 4.5,   Decimals = 2 },
                    }
                },

                // ── 设备 2：加工中心 ─────────────────────────────────────────────
                new Device
                {
                    // 与设备 1 相同的参数名，但设备不同；DeviceId 用来区分采样属于哪台设备。
                    Id = "CNC-02",
                    // 界面显示用的中文名称。
                    Name = "加工中心 2 号",
                    // 设备初始状态：模拟开始时假定为“运行中”。
                    State = DeviceState.Running,
                    Parameters = new ParameterDef[]
                    {
                        // 主轴温度：°C，20 ~ 85（上限与设备 1 不同），保留 1 位小数。
                        new ParameterDef { Name = "主轴温度", Unit = "°C",  LowerLimit = 20, UpperLimit = 85,    Decimals = 1 },
                        // 主轴转速：r/min，0 ~ 15000（上限与设备 1 不同），保留 0 位小数。
                        new ParameterDef { Name = "主轴转速", Unit = "r/min", LowerLimit = 0,  UpperLimit = 15000, Decimals = 0 },
                        // 振动：mm/s，0 ~ 4.5，保留 2 位小数。
                        new ParameterDef { Name = "振动",     Unit = "mm/s", LowerLimit = 0,  UpperLimit = 4.5,   Decimals = 2 },
                    }
                },

                // ── 设备 3：焊接机器人 ───────────────────────────────────────────
                new Device
                {
                    Id = "ROBOT-01",
                    Name = "焊接机器人 1 号",
                    State = DeviceState.Running,
                    Parameters = new ParameterDef[]
                    {
                        // 关节温度：°C，20 ~ 80，保留 1 位小数。
                        new ParameterDef { Name = "关节温度", Unit = "°C",  LowerLimit = 20,  UpperLimit = 80,  Decimals = 1 },
                        // 焊接电流：A，80 ~ 260，保留 0 位小数（电流以整数安培显示）。
                        new ParameterDef { Name = "焊接电流", Unit = "A",   LowerLimit = 80,  UpperLimit = 260, Decimals = 0 },
                        // 气压：MPa，0.4 ~ 0.7，保留 2 位小数（气压量级小，需要两位小数观察波动）。
                        new ParameterDef { Name = "气压",     Unit = "MPa", LowerLimit = 0.4, UpperLimit = 0.7, Decimals = 2 },
                    }
                }
            };
        }
    }
}