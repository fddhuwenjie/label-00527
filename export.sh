#!/bin/bash
# 坦克大战 Unity 项目 - 命令行导出脚本
# 将 Unity 项目导出为 WebGL，供微信小游戏转换使用
#
# 前置条件: 已安装 Unity Editor (2021.3 LTS 或更高)
# 无需 Unity Hub，但需有 Unity 可执行文件
#
# 用法: ./export.sh [Unity路径]
# 示例: ./export.sh
#       ./export.sh /Applications/Unity/Hub/Editor/2021.3.30f1/Unity.app/Contents/MacOS/Unity

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_DIR="$SCRIPT_DIR/TankBattle-Unity"
OUTPUT_DIR="$PROJECT_DIR/WebGLBuild"
LOG_FILE="$SCRIPT_DIR/export.log"

# 查找 Unity 可执行文件
find_unity() {
    if [ -n "$1" ]; then
        if [ -x "$1" ]; then
            echo "$1"
            return
        else
            echo "错误: 指定的 Unity 路径不可执行: $1" >&2
            exit 1
        fi
    fi

    # Mac 常见路径
    if [ -d "/Applications/Unity/Hub/Editor" ]; then
        for ver in /Applications/Unity/Hub/Editor/*/; do
            p="${ver}Unity.app/Contents/MacOS/Unity"
            if [ -x "$p" ]; then
                echo "$p"
                return
            fi
        done
    fi
    if [ -x "/Applications/Unity/Unity.app/Contents/MacOS/Unity" ]; then
        echo "/Applications/Unity/Unity.app/Contents/MacOS/Unity"
        return
    fi

    # Linux 常见路径
    if [ -x "/opt/Unity/Editor/Unity" ]; then
        echo "/opt/Unity/Editor/Unity"
        return
    fi

    echo ""
}

echo "=========================================="
echo "  坦克大战 - Unity WebGL 导出脚本"
echo "=========================================="
echo ""

# 检查项目目录
if [ ! -d "$PROJECT_DIR" ]; then
    echo "错误: 未找到 Unity 项目目录: $PROJECT_DIR" >&2
    exit 1
fi

# 查找 Unity
UNITY=$(find_unity "$1")
if [ -z "$UNITY" ]; then
    echo "错误: 未找到 Unity 可执行文件" >&2
    echo "" >&2
    echo "请安装 Unity Editor (2021.3 LTS+):" >&2
    echo "  https://unity.com/download" >&2
    echo "" >&2
    echo "或指定 Unity 路径:" >&2
    echo "  ./export.sh /Applications/Unity/Hub/Editor/2021.3.30f1/Unity.app/Contents/MacOS/Unity" >&2
    exit 1
fi

echo "Unity: $UNITY"
echo "项目: $PROJECT_DIR"
echo "输出: $OUTPUT_DIR"
echo "日志: $LOG_FILE"
echo ""

# 执行导出
echo "开始导出 (请耐心等待，首次可能需要数分钟)..."
"$UNITY" \
    -batchmode \
    -nographics \
    -projectPath "$PROJECT_DIR" \
    -buildTarget WebGL \
    -executeMethod BatchExport.Export \
    -quit \
    -logFile "$LOG_FILE"

EXIT_CODE=$?

if [ $EXIT_CODE -eq 0 ]; then
    echo ""
    echo "=========================================="
    echo "  导出成功!"
    echo "=========================================="
    echo ""
    echo "WebGL 构建输出: $OUTPUT_DIR"
    echo ""
    echo "下一步 - 转换为微信小游戏:"
    echo "  1. 安装微信小游戏 Unity 转换插件:"
    echo "     https://github.com/wechat-miniprogram/minigame-unity-webgl-transform"
    echo ""
    echo "  2. 用微信开发者工具导入转换后的目录"
    echo ""
else
    echo ""
    echo "导出失败 (退出码: $EXIT_CODE)"
    echo "请查看日志: $LOG_FILE"
    exit $EXIT_CODE
fi
