# 1. GIAI ĐOẠN BUILD
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# --- SỬA TÊN THƯ MỤC Ở ĐÂY ---
# Copy file csproj (Lưu ý: Kiểm tra xem file .csproj trong thư mục EVAndBatteryTradingAPI tên là gì)
# Giả định tên file csproj cũng là EVAndBatteryTradingAPI.csproj. Nếu khác, hãy sửa lại tên file.
COPY ["EVAndBatteryTradingAPI/EVAndBatteryTradingAPI.csproj", "EVAndBatteryTradingAPI/"]
COPY ["BLL/BLL.csproj", "BLL/"]
COPY ["DAL/DAL.csproj", "DAL/"]

# Restore
RUN dotnet restore "EVAndBatteryTradingAPI/EVAndBatteryTradingAPI.csproj"

# Copy source code
COPY . .

# Build & Publish
WORKDIR "/src/EVAndBatteryTradingAPI"
RUN dotnet build "EVAndBatteryTradingAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EVAndBatteryTradingAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. GIAI ĐOẠN RUN
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=publish /app/publish .

# --- QUAN TRỌNG: TÊN FILE DLL ---
# Vào thư mục bin/Debug/net9.0 kiểm tra xem file .dll tên gì. 
# Thường nó sẽ trùng tên với file .csproj.
ENTRYPOINT ["dotnet", "EVAndBatteryTradingAPI.dll"]