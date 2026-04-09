# 使用多阶段构建，支持 ARM 和 X86 架构
# Stage 1: 构建阶段
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG TARGETARCH

WORKDIR /src

# 复制项目文件并恢复依赖
COPY TaiXuDaLu.csproj .
RUN dotnet restore TaiXuDaLu.csproj -a $TARGETARCH

# 复制源代码
COPY *.cs ./
COPY Logging/ ./Logging/
COPY Data/ ./Data/
COPY gameconfig.json ./

# 构建并发布项目
RUN dotnet publish TaiXuDaLu.csproj -c Release -a $TARGETARCH --no-restore -o /app/publish

# Stage 2: 运行阶段
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# 从构建阶段复制发布文件
COPY --from=build /app/publish .

# 设置入口点
ENTRYPOINT ["dotnet", "TaiXuDaLu.dll"]
