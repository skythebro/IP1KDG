const path = require('path');
const MiniCssExtractPlugin = require("mini-css-extract-plugin");

module.exports = {
    entry: {
        upload: './src/js/upload.js',
        site: './src/js/site.ts',
        UserFlow: './src/js/UserFlow.ts',
        Subtheme: './src/js/Subtheme.ts',
        CameraAi: './src/js/CameraAi.ts',
        FlowChart: './src/js/FlowChart.js',
        FlowEditor: './src/js/FlowEditor.ts',
    },
    output: {
        filename: '[name].entry.js',
        path: path.resolve(__dirname, '..', 'wwwroot', 'dist')
    },
    devtool: 'source-map',
    mode: 'development',
    module: {
        rules: [
            {
                test: /\.ts$/i,
                use: ["ts-loader"],
                exclude: /node_modules/
            },
            {
                test: /\.s?css$/,
                use: [
                    //"style-loader",
                    MiniCssExtractPlugin.loader,
                    "css-loader",
                    "sass-loader"
                ]
            },
            {test: /\.(png|svg|jpg|jpeg|gif|webp)$/i, type: "asset"},
            {test: /\.(woff2?|eot|ttf|otf)$/i, type: "asset"}
        ]
    },
    plugins: [
        new MiniCssExtractPlugin({
            filename: "[name].css"
        })
    ],
    resolve: {
        extensions: ['.ts', '.js'],
    },
};