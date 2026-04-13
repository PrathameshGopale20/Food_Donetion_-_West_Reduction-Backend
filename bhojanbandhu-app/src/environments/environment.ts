export const environment = {
  production: false,
  // Match launch profile `https` (launchSettings.json): https://localhost:7046
  // For HTTP-only profile: dotnet run --launch-profile http → set apiBaseUrl to http://localhost:5231
  // Runtime override: localStorage.setItem('bb_api_base', 'http://localhost:5231')
  apiBaseUrl: 'https://localhost:7046'
};
