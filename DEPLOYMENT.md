# LionsChat Backend - Render Deployment Guide

## Prerequisites
- Docker installed locally (for testing)
- PostgreSQL database (you can use your existing Azure PostgreSQL or create one on Render)
- Git repository pushed to GitHub

## Deployment Steps

### 1. Push Code to GitHub
Make sure your backend code is in a separate repository: `LionsChatApp-Backend`

### 2. Configure Render

1. Go to [Render Dashboard](https://dashboard.render.com/)
2. Click **"New +"** → **"Web Service"**
3. Connect your GitHub repository: `jerrylokoroi/LionsChatApp-Backend`
4. Configure the service:
   - **Name**: `lionschatapp-backend` (or your preferred name)
   - **Region**: Oregon (US West) - or your preferred region
   - **Branch**: `main`
   - **Root Directory**: Leave empty (or set if you have monorepo)
   - **Runtime**: Docker
   - **Dockerfile Path**: `./Dockerfile`
   - **Instance Type**: Free (or paid for better performance)

### 3. Environment Variables

Add these environment variables in Render:

| Variable Name | Value | Description |
|--------------|-------|-------------|
| `ASPNETCORE_ENVIRONMENT` | `Production` | ASP.NET Core environment |
| `ConnectionStrings__LionsChatDbConnectionString` | `Host=your-db-host;Port=5432;Database=LionsChatDb;Username=your-username;Password=your-password` | PostgreSQL connection string |
| `JwtSettings__SecretKey` | (Generate a secure random string) | JWT secret key - use a strong random string |
| `JwtSettings__Issuer` | `https://lionschatapp-backend.onrender.com` | JWT issuer - use your Render URL |
| `JwtSettings__Audience` | `lionschatinfoapi` | JWT audience |

**Important Notes:**
- For `JwtSettings__SecretKey`, generate a secure random string (at least 32 characters)
- Update `JwtSettings__Issuer` with your actual Render URL after deployment
- Use double underscores (`__`) for nested configuration in environment variables

### 4. Deploy

1. Click **"Create Web Service"**
2. Render will automatically build and deploy your Docker container
3. Wait for the build to complete (first build may take 5-10 minutes)
4. Once deployed, note your service URL: `https://lionschatapp-backend.onrender.com`

### 5. Update CORS Settings

After getting your Vercel URL, you need to update the CORS settings:

1. The backend is already configured to allow: `https://lionschatapp-frontend.vercel.app`
2. If your Vercel URL is different, update [Program.cs](LLFS.LionsChat.API/Program.cs) line 25
3. Push the changes and Render will auto-deploy

### 6. Test Your API

Once deployed, test your API:
```bash
# Health check (if you have one)
curl https://lionschatapp-backend.onrender.com/api/health

# Or try accessing Swagger (if enabled in production)
https://lionschatapp-backend.onrender.com/swagger
```

## Troubleshooting

### Build Fails
- Check Render logs for specific error messages
- Ensure all project references in the solution are correct
- Verify Dockerfile paths match your project structure

### Database Connection Issues
- Verify PostgreSQL connection string is correct
- Ensure database allows connections from Render's IP ranges
- Check if database user has proper permissions

### CORS Errors
- Verify frontend URL is added to CORS policy in Program.cs
- Check that the URL includes the protocol (https://)
- Make sure there are no trailing slashes

### Free Tier Limitations
- Free tier services spin down after 15 minutes of inactivity
- First request after spin-down may take 30-60 seconds
- Consider upgrading to a paid plan for production apps

## Files Created for Deployment

- `Dockerfile` - Multi-stage Docker build for .NET 9.0
- `.dockerignore` - Excludes unnecessary files from Docker build
- `render.yaml` - Optional infrastructure as code configuration

## Post-Deployment

1. Update the frontend config with your Render URL
2. Test all API endpoints
3. Monitor logs in Render dashboard
4. Set up custom domain (optional)
