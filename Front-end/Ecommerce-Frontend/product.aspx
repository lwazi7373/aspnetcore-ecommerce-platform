<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="product.aspx.cs" Inherits="IFM2B_Group_Prac.product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Products - Maintaincycle</title>
     <!-- Plugins CSS -->
    <link rel="stylesheet" href="assets/css/plugins.css">
    <!-- Main Style CSS -->
    <link rel="stylesheet" href="assets/css/style.css">
    <link rel="stylesheet" href="assets/css/responsive.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
                       <!--Page Content-->
        <main id="page-content">
            <!--Categories Content-->
            <div class="section pb-0">
                <div class="container">
                    <div class="row">
                      <!--Sidebar-->
                        <div class="col-12 col-sm-12 col-md-12 col-lg-3 sidebar filterbar order-2 order-lg-0 order-md-2 order-sm-2">
                            <div class="closeFilter d-block d-lg-none"><i class="cps cp-times"></i></div>
                            <div class="sidebar-filters">
                               
                            </div>
                        </div>
                        <!--End Sidebar-->
                        
                        <!--Content-->
                        <div class="col-12 col-sm-12 col-md-12 col-lg-9 main-col">

                            <!--Product Grid-->
                            <div class="products-grid">                              
                                <div class="row" id="prodItem" runat="server">
                                     <!--Product
                                    <div class="col-6 col-sm-6 col-md-4 col-lg-4">                                        
                                        <div class="item">                                           
                                            <div class="product-image">
                                                <a href="#" class="rounded-3 product-thumb">                                                   
                                                    <img class="primary blur-up lazyload rounded-3" data-src="assets/images/products/slickstyres.png" src="assets/images/products/slickstyres.png" alt="Hankook DynaPro AT-m RF10" title="Hankook DynaPro AT-m RF10" />                                                   
                                                    <img class="hover blur-up lazyload rounded-3" data-src="assets/images/products/slickstyres.png" src="assets/images/products/slickstyres.png" alt="Hankook DynaPro AT-m RF10" title="Hankook DynaPro AT-m RF10" />                                                    
                                                </a>                                               
                                                <div class="product-labels"><span class="lbl on-sale rounded">-5%</span></div>                                               
                                                <div class="button-hover">
                                                    <a href="#" class="btn btn-wishlist" title="Wishlist"><i class="cpr cp-heart"></i></a>
                                                    <a class="btn pro-addtocart-popup rounded btn-cart btn-primary" href="#" title="Add To Cart"><i class="cps cp-shopping-cart"></i></a>
                                                </div>                                               
                                            </div>                                            
                                            <div class="product-details d-flex">
                                                <div class="product-details-in">
                                                    <div class="h3"><a href="#">Hankook DynaPro AT-m RF10</a></div>
                                                    <div class="price-box"><span class="price">$450.00</span></div>
                                                </div>
                                            </div>                                            
                                        </div>                                        
                                    </div> -->
                                </div>
                            </div>
                            <!--End Product Grid-->
                            
                            <!--Pagination-->
                            <div class="row">
                                <div class="col-12">
                                    <div class="pagination">
                                    <div class="container">
                                        <ul class="d-flex align-items-center justify-content-center">
                                            <li class="prev arrow"><a href="#"><i class="cps cp-arrow-left"></i></a></li>
                                            <li class="active"><a href="#">1</a></li>
                                            <li><a href="#">2</a></li>
                                            <li><a href="#">3</a></li>
                                            <li><a href="#">...</a></li>
                                            <li><a href="#">5</a></li>
                                            <li class="next arrow"><a href="#"><i class="cps cp-arrow-right"></i></a></li>
                                        </ul>
                                    </div>
                                </div>
                                </div>
                            </div>
                            <!--End Pagination-->
                        </div>
                        <!--End Content-->
                    </div>
                </div>
            </div>
            <!--End Categories Content-->
            
        </main><!--End Page Content-->
</asp:Content>
