locals {
  project         = lower(var.project)
  stage_code      = lower(terraform.workspace)
  resource_prefix = "${local.project}-${local.stage_code}"
  key_vault_secret_names = {
    sql_admin_password              = "SqlAdminPassword"
    storage_connection_string       = "StorageConnectionString"
    web_api_sqldb_user_password     = "WebApiSqlDbUserPassword"
    web_api_sqldb_connection_string = "WebApiSqlDbConnectionString"
    web_api_admin_password          = "WebApiAdminPassword"
    jwt_secret                      = "JwtSecret"
  }
  # CORS needs full origins (scheme://host[:port]). Anything else, such as the "UNKNOWN" spa_url
  # placeholder, is dropped: Azure SignalR rejects it with "BadArgument: Invalid arguments", and in
  # App Service CORS it can never match a browser's Origin header anyway.
  cors_allowed_origins = [
    for origin in (var.allow_dev ? concat([var.spa_url], coalesce(var.dev_urls, [])) : [var.spa_url]) :
    trimsuffix(origin, "/") if can(regex("^https?://[^/]+/?$", origin))
  ]
  default_tags = {
    stage      = local.stage_code
    managed-by = "terraform"
  }
}
